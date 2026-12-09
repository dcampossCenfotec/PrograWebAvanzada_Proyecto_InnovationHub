using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public sealed partial class RequestsService
{
    public async Task<ServiceResult<RequestDecisionResultDto>>
        DecideAsync(
            string id,
            Guid actorId,
            RequestDecisionDto input,
            IReadOnlyDictionary<string, string[]> query,
            CancellationToken ct)
    {
        if (ParticipationValidation.EmptyQuery(query) is { } queryError)
            return Fail<RequestDecisionResultDto>(queryError);

        var validation =
            RequestDecisionValidation.Read(input);

        if (validation.Error is { } error)
            return Fail<RequestDecisionResultDto>(error);

        if (!ContractId.TryParse(id, out var key))
            return Fail<RequestDecisionResultDto>(
                ParticipationValidation.InvalidId()
            );

        var values = validation.Value!;

        return await TransactAsync<RequestDecisionResultDto>(
            async () =>
            {
                var identity = await GetIdentityAsync(key, ct);

                if (identity is null)
                    return Fail<RequestDecisionResultDto>(
                        ParticipationValidation.NotFound()
                    );

                var initiative =
                    await context.Initiatives.FindAsync(
                        new object[] { identity.InitiativeId },
                        ct
                    );

                if (initiative is null)
                    return Fail<RequestDecisionResultDto>(
                        ParticipationValidation.NotFound()
                    );

                if (initiative.OwnerId != actorId)
                    return Fail<RequestDecisionResultDto>(
                        ParticipationValidation.Forbidden()
                    );

                var now =
                    await TouchInitiativeAsync(initiative, ct);

                var request =
                    await context.ParticipationRequests.FindAsync(
                        new object[] { key },
                        ct
                    );

                if (request is null)
                    return Fail<RequestDecisionResultDto>(
                        ParticipationValidation.NotFound()
                    );

                if (request.State != "pending")
                    return Fail<RequestDecisionResultDto>(
                        ParticipationValidation.StateConflict()
                    );

                var accepted = values.Decision == "accepted";

                if (accepted)
                {
                    if (!IsRequestable(initiative.State))
                    {
                        return Fail<RequestDecisionResultDto>(
                            ParticipationValidation.StateConflict()
                        );
                    }

                    var applicantActive =
                        await context.Users.AnyAsync(
                            user =>
                                user.Id == request.ApplicantId &&
                                user.Active,
                            ct
                        );

                    if (!applicantActive)
                    {
                        return Fail<RequestDecisionResultDto>(
                            ParticipationValidation.StateConflict()
                        );
                    }

                    if (await HasActiveMembershipAsync(
                        initiative.Id,
                        request.ApplicantId,
                        ct))
                    {
                        return Fail<RequestDecisionResultDto>(
                            ActiveMember(
                                "El solicitante ya forma parte del equipo."
                            )
                        );
                    }
                }

                request.State = values.Decision;
                request.DecisionComment = values.Comment;
                request.DecidedAt = now;
                request.UpdatedAt = now;

                MembershipDecisionDto? membershipResult = null;

                if (accepted)
                {
                    var membership = new Membership
                    {
                        Id = Guid.NewGuid(),
                        InitiativeId = initiative.Id,
                        UserId = request.ApplicantId,
                        SourceRequestId = request.Id,
                        Role = request.Role,
                        State = "active",
                        JoinedAt = now,
                        RetiredAt = null
                    };

                    context.Memberships.Add(membership);

                    var membershipEvent = new MembershipEvent
                    {
                        Id = Guid.NewGuid(),
                        MembershipId = membership.Id,
                        ActorId = actorId,
                        RequestId = request.Id,
                        Type = "joined",
                        OccurredAt = now
                    };

                    context.MembershipEvents.Add(membershipEvent);

                    if (initiative.State == "published")
                        initiative.State = "forming_team";

                    // Una iniciativa converted conserva su estado.

                    membershipResult =
                        new MembershipDecisionDto(
                            membership.Id,
                            membership.State
                        );
                }

                await context.SaveChangesAsync(ct);

                var requestDto =
                    await ProjectRequestAsync(request.Id, ct);

                var result = new RequestDecisionResultDto(
                    requestDto,
                    membershipResult
                );

                return ServiceResult<
                    RequestDecisionResultDto>.Success(result);
            },
            ct
        );
    }
}
