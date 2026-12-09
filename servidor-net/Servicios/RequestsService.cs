using System.Linq.Expressions;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public sealed partial class RequestsService
{
    private readonly InnovationHubContext context;
    private readonly TimeProvider clock;

    public RequestsService(
        InnovationHubContext context,
        TimeProvider clock)
    {
        this.context = context;
        this.clock = clock;
    }

    private static readonly Expression<
        Func<ParticipationRequest, ParticipationRequestDto>> Projection
        = request => new ParticipationRequestDto(
            request.Id,
            new RequestInitiativeDto(
                request.InitiativeId,
                request.Initiative.Title
            ),
            new RequestPersonDto(
                request.ApplicantId,
                request.Applicant.FirstName,
                request.Applicant.LastName
            ),
            request.Message,
            new SkillDto(
                request.OfferedSkillId,
                request.OfferedSkill.Name
            ),
            request.Role,
            request.Availability,
            request.State,
            request.DecisionComment,
            request.CreatedAt,
            request.UpdatedAt,
            request.DecidedAt
        );

    public async Task<ServiceResult<PagedResponse<ParticipationRequestDto>>>
        ListAsync(
            IReadOnlyDictionary<string, string[]> query,
            Guid actorId,
            CancellationToken ct)
    {
        var validation = ParticipationValidation.ReadQuery(query);

        if (validation.Error is { } error)
            return Fail<PagedResponse<ParticipationRequestDto>>(error);

        var input = validation.Value!;

        var source = context.ParticipationRequests.AsNoTracking();

        source = input.Scope == "mine"
            ? source.Where(r => r.ApplicantId == actorId)
            : source.Where(r => r.Initiative.OwnerId == actorId);

        if (input.InitiativeId is { } initiativeId)
            source = source.Where(r => r.InitiativeId == initiativeId);

        if (input.State is { } state)
            source = source.Where(r => r.State == state);

        if (input.Skill is { } skill)
            source = source.Where(r => r.OfferedSkillId == skill);

        if (input.Role is { } role)
        {
            source = source.Where(r =>
                EF.Functions.Collate(
                    r.Role,
                    ParticipationValidation.RoleCollation
                ).Contains(role)
            );
        }

        if (input.From is { } from)
            source = source.Where(r => r.CreatedAt >= from);

        if (input.To is { } to)
            source = source.Where(r => r.CreatedAt <= to);

        var total = await source.LongCountAsync(ct);

        var ordered = (input.Sort, input.Descending) switch
        {
            ("updatedAt", false) =>
                source.OrderBy(r => r.UpdatedAt),

            ("updatedAt", true) =>
                source.OrderByDescending(r => r.UpdatedAt),

            ("state", false) =>
                source.OrderBy(r => r.State),

            ("state", true) =>
                source.OrderByDescending(r => r.State),

            ("createdAt", false) =>
                source.OrderBy(r => r.CreatedAt),

            _ => source.OrderByDescending(r => r.CreatedAt)
        };

        ordered = input.Descending
            ? ordered.ThenByDescending(r => r.Id.ToString())
            : ordered.ThenBy(r => r.Id.ToString());

        List<ParticipationRequestDto> data = input.Page.Offset >= total
            ? []
            : await ordered
                .Skip(checked((int)input.Page.Offset))
                .Take(input.Page.Size)
                .Select(Projection)
                .ToListAsync(ct);

        return ServiceResult<
            PagedResponse<ParticipationRequestDto>>.Success(
            new PagedResponse<ParticipationRequestDto>(
                data,
                CatalogService.Pagination(input.Page, total)
            )
        );
    }

    public async Task<ServiceResult<ParticipationRequestDto>> GetAsync(
        string id,
        IReadOnlyDictionary<string, string[]> query,
        Guid actorId,
        CancellationToken ct)
    {
        if (ParticipationValidation.EmptyQuery(query) is { } queryError)
            return Fail<ParticipationRequestDto>(queryError);

        if (!ContractId.TryParse(id, out var key))
            return Fail<ParticipationRequestDto>(
                ParticipationValidation.InvalidId()
            );

        var metadata = await context.ParticipationRequests
            .AsNoTracking()
            .Where(r => r.Id == key)
            .Select(r => new
            {
                r.ApplicantId,
                r.Initiative.OwnerId
            })
            .SingleOrDefaultAsync(ct);

        if (metadata is null)
            return Fail<ParticipationRequestDto>(
                ParticipationValidation.NotFound()
            );

        if (metadata.ApplicantId != actorId &&
            metadata.OwnerId != actorId)
        {
            return Fail<ParticipationRequestDto>(
                ParticipationValidation.Forbidden()
            );
        }

        var dto = await context.ParticipationRequests
            .AsNoTracking()
            .Where(r =>
                r.Id == key &&
                (r.ApplicantId == actorId ||
                 r.Initiative.OwnerId == actorId))
            .Select(Projection)
            .SingleOrDefaultAsync(ct);

        return dto is null
            ? Fail<ParticipationRequestDto>(
                ParticipationValidation.NotFound()
            )
            : ServiceResult<ParticipationRequestDto>.Success(dto);
    }

    private static ServiceResult<T> Fail<T>(ServiceError error)
        => ServiceResult<T>.Failure(error);
}
