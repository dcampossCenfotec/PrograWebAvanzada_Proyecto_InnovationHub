using InnovationHub.ServidorNet.Dtos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public sealed partial class RequestsService
{
    public async Task<ServiceResult<PagedResponse<MembershipDto>>>
        ListMembersAsync(
            string id,
            Guid? actorId,
            IReadOnlyDictionary<string, string[]> query,
            CancellationToken ct)
    {
        if (!ContractId.TryParse(id, out var initiativeId))
        {
            return Fail<PagedResponse<MembershipDto>>(
                ParticipationValidation.InvalidId()
            );
        }

        var validation =
            ParticipationValidation.ReadQuery(query, true);

        if (validation.Error is { } error)
            return Fail<PagedResponse<MembershipDto>>(error);

        var input = validation.Value!;

        var initiative = await context.Initiatives
            .AsNoTracking()
            .Where(entry => entry.Id == initiativeId)
            .Select(entry => new
            {
                entry.OwnerId,
                entry.Visibility,
                entry.State,
                IsMember = actorId != null &&
                    entry.Memberships.Any(member =>
                        member.UserId == actorId &&
                        member.State == "active")
            })
            .SingleOrDefaultAsync(ct);

        if (initiative is null)
            return Fail<PagedResponse<MembershipDto>>(
                ParticipationValidation.NotFound()
            );

        var access = InitiativeAccess.RequireDetails(
            initiative.OwnerId,
            initiative.Visibility,
            initiative.State,
            actorId,
            initiative.IsMember
        );

        if (access is not null)
            return Fail<PagedResponse<MembershipDto>>(access);

        var source = context.Memberships
            .AsNoTracking()
            .Where(member =>
                member.InitiativeId == initiativeId &&
                member.State == "active");

        // Revalidar acceso dentro de SQL antes de contar o proyectar.
        source = source.Where(member =>
            member.Initiative.OwnerId == actorId ||
            (
                member.Initiative.State != "draft" &&
                member.Initiative.State != "archived" &&
                (
                    member.Initiative.Visibility == "public" ||
                    (
                        actorId != null &&
                        member.Initiative.Visibility ==
                            "institutional"
                    ) ||
                    (
                        actorId != null &&
                        member.Initiative.Memberships.Any(
                            entry =>
                                entry.UserId == actorId &&
                                entry.State == "active"
                        )
                    )
                )
            )
        );

        if (input.Skill is { } skill)
        {
            source = source.Where(member =>
                member.User.UserSkills.Any(
                    entry => entry.SkillId == skill)
            );
        }

        if (input.Role is { } role)
        {
            source = source.Where(member =>
                EF.Functions.Collate(
                    member.Role,
                    ParticipationValidation.RoleCollation
                ).Contains(role)
            );
        }

        var total = await source.LongCountAsync(ct);

        var ordered = (input.Sort, input.Descending) switch
        {
            ("firstName", false) =>
                source.OrderBy(member =>
                    EF.Functions.Collate(
                        member.User.FirstName,
                        CatalogService.Binary)),

            ("firstName", true) =>
                source.OrderByDescending(member =>
                    EF.Functions.Collate(
                        member.User.FirstName,
                        CatalogService.Binary)),

            ("lastName", false) =>
                source.OrderBy(member =>
                    EF.Functions.Collate(
                        member.User.LastName,
                        CatalogService.Binary)),

            ("lastName", true) =>
                source.OrderByDescending(member =>
                    EF.Functions.Collate(
                        member.User.LastName,
                        CatalogService.Binary)),

            ("role", false) =>
                source.OrderBy(member =>
                    EF.Functions.Collate(
                        member.Role,
                        CatalogService.Binary)),

            ("role", true) =>
                source.OrderByDescending(member =>
                    EF.Functions.Collate(
                        member.Role,
                        CatalogService.Binary)),

            ("joinedAt", true) =>
                source.OrderByDescending(member =>
                    member.JoinedAt),

            _ =>
                source.OrderBy(member => member.JoinedAt)
        };

        ordered = input.Descending
            ? ordered.ThenByDescending(member =>
                member.Id.ToString())
            : ordered.ThenBy(member =>
                member.Id.ToString());

        List<MembershipDto> data =
            input.Page.Offset >= total
                ? []
                : await ordered
                    .Skip(checked((int)input.Page.Offset))
                    .Take(input.Page.Size)
                    .Select(member => new MembershipDto(
                        member.Id,
                        member.InitiativeId,
                        new RequestPersonDto(
                            member.UserId,
                            member.User.FirstName,
                            member.User.LastName
                        ),
                        member.Role,
                        member.State,
                        member.JoinedAt,
                        member.RetiredAt
                    ))
                    .ToListAsync(ct);

        return ServiceResult<
            PagedResponse<MembershipDto>>.Success(
                new PagedResponse<MembershipDto>(
                    data,
                    CatalogService.Pagination(
                        input.Page,
                        total
                    )
                )
            );
    }

    public Task<ServiceResult<bool>> RemoveMemberAsync(
        string id,
        string userId,
        Guid actorId,
        IReadOnlyDictionary<string, string[]> query,
        bool hasBody,
        CancellationToken ct)
    {
        if (!ContractId.TryParse(id, out var initiativeId) ||
            !ContractId.TryParse(userId, out var memberId))
        {
            return Task.FromResult(
                Fail<bool>(
                    ParticipationValidation.InvalidId()
                )
            );
        }

        if (ParticipationValidation.NoPayload(
            query, hasBody) is { } payloadError)
        {
            return Task.FromResult(
                Fail<bool>(payloadError)
            );
        }

        return TransactAsync<bool>(
            async () =>
            {
                var initiative =
                    await context.Initiatives.FindAsync(
                        new object[] { initiativeId },
                        ct
                    );

                if (initiative is null)
                    return Fail<bool>(
                        ParticipationValidation.NotFound()
                    );

                if (initiative.OwnerId != actorId)
                    return Fail<bool>(
                        ParticipationValidation.Forbidden()
                    );

                if (memberId == initiative.OwnerId)
                {
                    return Fail<bool>(
                        new ServiceError(
                            ServiceErrorKind.Conflict,
                            "STATE_CONFLICT",
                            "El propietario no puede retirarse a sí mismo."
                        )
                    );
                }

                var now =
                    await TouchInitiativeAsync(initiative, ct);

                var membership =
                    await context.Memberships
                        .SingleOrDefaultAsync(
                            entry =>
                                entry.InitiativeId ==
                                    initiativeId &&
                                entry.UserId == memberId &&
                                entry.State == "active",
                            ct
                        );

                if (membership is null)
                    return Fail<bool>(
                        ParticipationValidation.NotFound()
                    );

                membership.State = "retired";
                membership.RetiredAt = now;

                context.MembershipEvents.Add(
                    new Modelos.MembershipEvent
                    {
                        Id = Guid.NewGuid(),
                        MembershipId = membership.Id,
                        ActorId = actorId,
                        RequestId = membership.SourceRequestId,
                        Type = "retired",
                        OccurredAt = now
                    }
                );

                await context.SaveChangesAsync(ct);

                return ServiceResult<bool>.Success(true);
            },
            ct
        );
    }
}
