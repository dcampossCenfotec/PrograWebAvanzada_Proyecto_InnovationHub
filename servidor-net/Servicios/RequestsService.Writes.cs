using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public sealed partial class RequestsService
{
    public async Task<ServiceResult<ParticipationRequestDto>>
        CreateAsync(
            string id,
            Guid actorId,
            CreateRequestDto input,
            IReadOnlyDictionary<string, string[]> query,
            CancellationToken ct)
    {
        if (ParticipationValidation.EmptyQuery(query) is { } queryError)
            return Fail<ParticipationRequestDto>(queryError);

        if (!ContractId.TryParse(id, out var initiativeId))
            return Fail<ParticipationRequestDto>(
                ParticipationValidation.InvalidId()
            );

        var validation = RequestWriteValidation.Read(input);

        if (validation.Error is { } error)
            return Fail<ParticipationRequestDto>(error);

        var values = validation.Value!;

        return await TransactAsync<ParticipationRequestDto>(
            async () =>
            {
                var initiative =
                    await context.Initiatives.FindAsync(
                        new object[] { initiativeId },
                        ct
                    );

                if (initiative is null)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.NotFound()
                    );

                if (initiative.OwnerId == actorId)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.StateConflict()
                    );

                // Bloquear la revisión común antes de inspeccionar
                // y modificar las relaciones dependientes.
                var now =
                    await TouchInitiativeAsync(initiative, ct);

                var isMember =
                    await HasActiveMembershipAsync(
                        initiativeId,
                        actorId,
                        ct
                    );

                var access = InitiativeAccess.RequireDetails(
                    initiative.OwnerId,
                    initiative.Visibility,
                    initiative.State,
                    actorId,
                    isMember
                );

                if (access is not null)
                    return Fail<ParticipationRequestDto>(access);

                if (!IsRequestable(initiative.State))
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.StateConflict()
                    );

                if (isMember)
                    return Fail<ParticipationRequestDto>(
                        ActiveMember(
                            "Ya formas parte de este equipo."
                        )
                    );

                if (await HasPendingRequestAsync(
                    initiativeId, actorId, ct))
                {
                    return Fail<ParticipationRequestDto>(
                        DuplicatePending(
                            "Ya tienes una solicitud pendiente en esta iniciativa."
                        )
                    );
                }

                if (!await HasOwnActiveSkillAsync(
                    actorId,
                    values.OfferedSkillId,
                    ct))
                {
                    return Fail<ParticipationRequestDto>(
                        RequestWriteValidation.InvalidSkill()
                    );
                }

                var request = new ParticipationRequest
                {
                    Id = Guid.NewGuid(),
                    InitiativeId = initiativeId,
                    ApplicantId = actorId,
                    OfferedSkillId = values.OfferedSkillId,
                    Message = values.Message,
                    Role = values.Role,
                    Availability = values.Availability,
                    State = "pending",
                    DecisionComment = null,
                    CreatedAt = now,
                    UpdatedAt = now,
                    DecidedAt = null
                };

                context.ParticipationRequests.Add(request);

                await context.SaveChangesAsync(ct);

                var dto = await ProjectRequestAsync(request.Id, ct);

                return ServiceResult<
                    ParticipationRequestDto>.Success(dto);
            },
            ct
        );
    }

    public Task<ServiceResult<ParticipationRequestDto>>
        UpdateAsync(
            string id,
            Guid actorId,
            UpdateRequestDto input,
            IReadOnlyDictionary<string, string[]> query,
            CancellationToken ct)
    {
        if (ParticipationValidation.EmptyQuery(query) is { } queryError)
            return Task.FromResult(
                Fail<ParticipationRequestDto>(queryError)
            );

        if (!ContractId.TryParse(id, out var key))
            return Task.FromResult(
                Fail<ParticipationRequestDto>(
                    ParticipationValidation.InvalidId()
                )
            );

        var validation = RequestWriteValidation.Read(input);

        if (validation.Error is { } error)
            return Task.FromResult(
                Fail<ParticipationRequestDto>(error)
            );

        return ChangePendingAsync(
            key,
            actorId,
            validation.Value!,
            false,
            ct
        );
    }

    public Task<ServiceResult<ParticipationRequestDto>>
        CancelAsync(
            string id,
            Guid actorId,
            IReadOnlyDictionary<string, string[]> query,
            bool hasBody,
            CancellationToken ct)
    {
        if (ParticipationValidation.NoPayload(
                query, hasBody) is { } payloadError)
        {
            return Task.FromResult(
                Fail<ParticipationRequestDto>(payloadError)
            );
        }

        if (!ContractId.TryParse(id, out var key))
        {
            return Task.FromResult(
                Fail<ParticipationRequestDto>(
                    ParticipationValidation.InvalidId()
                )
            );
        }

        return ChangePendingAsync(
            key,
            actorId,
            null,
            true,
            ct
        );
    }

    private Task<ServiceResult<ParticipationRequestDto>>
        ChangePendingAsync(
            Guid id,
            Guid actorId,
            RequestWriteValues? values,
            bool cancel,
            CancellationToken ct)
    {
        return TransactAsync<ParticipationRequestDto>(
            async () =>
            {
                var identity = await GetIdentityAsync(id, ct);

                if (identity is null)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.NotFound()
                    );

                if (identity.ApplicantId != actorId)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.Forbidden()
                    );

                var initiative =
                    await context.Initiatives.FindAsync(
                        new object[] { identity.InitiativeId },
                        ct
                    );

                if (initiative is null)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.NotFound()
                    );

                var now =
                    await TouchInitiativeAsync(initiative, ct);

                var request =
                    await context.ParticipationRequests.FindAsync(
                        new object[] { id },
                        ct
                    );

                if (request is null)
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.NotFound()
                    );

                if (request.State != "pending")
                    return Fail<ParticipationRequestDto>(
                        ParticipationValidation.StateConflict()
                    );

                if (cancel)
                {
                    request.State = "cancelled";
                }
                else
                {
                    var update = values!;

                    if (!await HasOwnActiveSkillAsync(
                        actorId,
                        update.OfferedSkillId,
                        ct))
                    {
                        return Fail<ParticipationRequestDto>(
                            RequestWriteValidation.InvalidSkill()
                        );
                    }

                    request.Message = update.Message;
                    request.Role = update.Role;
                    request.OfferedSkillId = update.OfferedSkillId;
                    request.Availability = update.Availability;
                }

                request.UpdatedAt = now;

                await context.SaveChangesAsync(ct);

                return ServiceResult<
                    ParticipationRequestDto>.Success(
                        await ProjectRequestAsync(id, ct)
                    );
            },
            ct
        );
    }
}
