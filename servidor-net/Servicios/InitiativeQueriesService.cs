using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface IInitiativeQueriesService
{
    Task<ServiceResult<PagedResponse<InitiativeDto>>> ListAsync(IReadOnlyDictionary<string,string[]> query,Guid? actorId,bool mine,CancellationToken cancellationToken);
    Task<ServiceResult<InitiativeDto>> GetAsync(string id,IReadOnlyDictionary<string,string[]> query,Guid? actorId,CancellationToken cancellationToken);
}

public sealed class InitiativeQueriesService(InnovationHubContext context):IInitiativeQueriesService
{
    public async Task<ServiceResult<PagedResponse<InitiativeDto>>> ListAsync(IReadOnlyDictionary<string,string[]> query,Guid? actorId,bool mine,CancellationToken cancellationToken)
    {
        if(mine&&actorId is null)return ServiceResult<PagedResponse<InitiativeDto>>.Failure(SessionService.RequiredError());
        var validation=InitiativeQueryValidation.Read(query,mine);
        if(validation.Error is {} error)return ServiceResult<PagedResponse<InitiativeDto>>.Failure(error);
        var input=validation.Value!;
        var source=context.Initiatives.AsNoTracking();
        if(mine)source=source.Where(i=>i.OwnerId==actorId);
        else source=source.Where(i=>i.State=="published"||i.State=="forming_team"||i.State=="converted");
        if(input.Type is {} type)source=source.Where(i=>i.Type==type);
        if(input.Category is {} category)source=source.Where(i=>i.CategoryId==category);
        if(input.Skill is {} skill)source=source.Where(i=>i.InitiativeSkills.Any(s=>s.SkillId==skill));
        if(input.State is {} state)source=source.Where(i=>i.State==state);
        var rows=Scope(source,actorId);
        if(!mine)
        {
            rows=rows.Where(r=>r.Entry.Visibility!="private"||r.Readable);
            if(actorId is null)rows=rows.Where(r=>r.Entry.Visibility=="public");
        }
        if(input.OwnerId is {} owner)rows=rows.Where(r=>r.Entry.OwnerId==owner&&r.Readable);
        if(input.Q is {} text)
        {
            var normalized=InitiativeSearch.Normalize(text);
            rows=rows.Where(r=>r.Readable?r.Entry.SearchText!.Contains(normalized):r.Entry.PublicSearchText!.Contains(normalized));
        }
        if(input.HasSpaces is {} spaces)rows=spaces
            ?rows.Where(r=>r.Entry.EstimatedMembers>r.MemberCount)
            :rows.Where(r=>r.Entry.EstimatedMembers<=r.MemberCount);
        var total=await rows.LongCountAsync(cancellationToken);
        var ordered=(input.Sort,input.Descending) switch
        {
            ("title",false)=>rows.OrderBy(r=>r.Entry.TitleSortKey),
            ("title",true)=>rows.OrderByDescending(r=>r.Entry.TitleSortKey),
            ("updatedAt",false)=>rows.OrderBy(r=>r.Entry.UpdatedAt),
            ("updatedAt",true)=>rows.OrderByDescending(r=>r.Entry.UpdatedAt),
            ("state",false)=>rows.OrderBy(r=>r.Entry.State),
            ("state",true)=>rows.OrderByDescending(r=>r.Entry.State),
            ("memberCount",false)=>rows.OrderBy(r=>r.MemberCount),
            ("memberCount",true)=>rows.OrderByDescending(r=>r.MemberCount),
            ("createdAt",false)=>rows.OrderBy(r=>r.Entry.CreatedAt),
            _=>rows.OrderByDescending(r=>r.Entry.CreatedAt)
        };
        ordered=input.Descending?ordered.ThenByDescending(r=>r.Entry.Id.ToString()):ordered.ThenBy(r=>r.Entry.Id.ToString());
        var data=input.Page.Offset>=total?[]:await Project(ordered.Skip(checked((int)input.Page.Offset)).Take(input.Page.Size),false)
            .AsSingleQuery().ToListAsync(cancellationToken);
        return ServiceResult<PagedResponse<InitiativeDto>>.Success(new(data.Select(ToDto).ToArray(),CatalogService.Pagination(input.Page,total)));
    }

    public async Task<ServiceResult<InitiativeDto>> GetAsync(string id,IReadOnlyDictionary<string,string[]> query,Guid? actorId,CancellationToken cancellationToken)
    {
        if(!ContractId.TryParse(id,out var key))return ServiceResult<InitiativeDto>.Failure(new(ServiceErrorKind.Validation,
            "VALIDATION_ERROR","Revisa los campos indicados.",new Dictionary<string,string>{["id"]="Debe ser un UUID válido."}));
        var fields=QueryValidation.ValidateNames(query,[]);
        if(fields.Count>0)return ServiceResult<InitiativeDto>.Failure(ProfileValidation.QueryError(
            fields.ToDictionary(p=>p.Key,_=>"Este campo no está permitido.")));
        var metadata=await context.Initiatives.AsNoTracking().Where(i=>i.Id==key)
            .Select(i=>new {i.OwnerId,i.Visibility,i.State,IsMember=actorId!=null&&i.Memberships.Any(m=>m.State=="active"&&m.UserId==actorId)})
            .SingleOrDefaultAsync(cancellationToken);
        if(metadata is null)return ServiceResult<InitiativeDto>.Failure(NotFound());
        var access=InitiativeAccess.RequireDetails(metadata.OwnerId,metadata.Visibility,metadata.State,actorId,metadata.IsMember);
        if(access is not null)return ServiceResult<InitiativeDto>.Failure(access);
        // Revalidar acceso en el SELECT evita exponer detalles si cambia visibilidad/estado entre lecturas.
        var row=await Project(Scope(context.Initiatives.AsNoTracking().Where(i=>i.Id==key),actorId).Where(r=>r.Readable),true)
            .AsSingleQuery().SingleOrDefaultAsync(cancellationToken);
        return row is null?ServiceResult<InitiativeDto>.Failure(NotFound()):ServiceResult<InitiativeDto>.Success(ToDto(row));
    }

    private static IQueryable<ReadScope> Scope(IQueryable<Initiative> source,Guid? actorId)=>source.Select(i=>new ReadScope
    {
        Entry=i,IsOwner=i.OwnerId==actorId,
        MemberCount=i.Memberships.Count(m=>m.State=="active"),
        IsMember=actorId!=null&&i.Memberships.Any(m=>m.State=="active"&&m.UserId==actorId),
        HasPending=actorId!=null&&i.Requests.Any(q=>q.ApplicantId==actorId&&q.State=="pending"),
        Authenticated=actorId!=null,
        Readable=i.OwnerId==actorId||((i.State!="draft"&&i.State!="archived")
            && ((actorId!=null&&i.Memberships.Any(m=>m.State=="active"&&m.UserId==actorId))
                ||i.Visibility=="public"||(actorId!=null&&i.Visibility=="institutional")))
    });

    private static IQueryable<ReadRow> Project(IQueryable<ReadScope> rows,bool detail)=>rows.Select(r=>new ReadRow(
        r.Entry.Id,r.Entry.Title,r.Entry.Type,r.Entry.Summary,new CategoryDto(r.Entry.Category.Id,r.Entry.Category.Name),
        r.Entry.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>new SkillDto(s.SkillId,s.Skill.Name)).ToArray(),
        r.Entry.EstimatedMembers,r.MemberCount,r.Entry.Visibility,r.Entry.State,r.IsOwner,r.IsMember,r.HasPending,r.Authenticated,r.Readable,
        r.Readable?(Guid?)r.Entry.OwnerId:null,r.Readable?r.Entry.Owner.FirstName:null,r.Readable?r.Entry.Owner.LastName:null,
        r.Entry.Tags.Where(t=>r.Readable).OrderBy(t=>t.Position).Select(t=>t.Value).ToArray(),
        r.Readable?(DateTimeOffset?)r.Entry.CreatedAt:null,r.Readable?(DateTimeOffset?)r.Entry.UpdatedAt:null,
        detail&&r.Readable?r.Entry.Description:null,detail&&r.Readable?r.Entry.Problem:null,detail&&r.Readable?r.Entry.Beneficiaries:null));

    private static InitiativeDto ToDto(ReadRow r)=>new(r.Id,r.Title,r.Type,r.Summary,r.Category,r.Skills,r.EstimatedMembers,
        r.MemberCount,Math.Max(0,r.EstimatedMembers-r.MemberCount),r.Visibility,r.State,
        new(r.Readable,r.IsOwner&&r.State!="archived",r.IsOwner,r.IsOwner&&r.State!="archived",
            r.Authenticated&&r.Readable&&r.State is ("published" or "forming_team" or "converted")&&!r.IsOwner&&!r.IsMember&&!r.HasPending,
            r.IsOwner,r.Readable,r.IsOwner&&r.State is ("published" or "forming_team")&&r.MemberCount>1),
        r.OwnerId is {} owner?new(owner,r.OwnerFirstName!,r.OwnerLastName!):null,r.Readable?r.Tags:null,
        r.CreatedAt,r.UpdatedAt,r.Description,r.Problem,r.Beneficiaries);
    private static ServiceError NotFound()=>new(ServiceErrorKind.NotFound,"NOT_FOUND","No se encontró el recurso solicitado.");

    private sealed class ReadScope
    {
        public Initiative Entry {get;init;}=null!;
        public int MemberCount {get;init;}
        public bool IsOwner {get;init;}
        public bool IsMember {get;init;}
        public bool HasPending {get;init;}
        public bool Authenticated {get;init;}
        public bool Readable {get;init;}
    }
    private sealed record ReadRow(Guid Id,string Title,string Type,string Summary,CategoryDto Category,SkillDto[] Skills,
        int EstimatedMembers,int MemberCount,string Visibility,string State,bool IsOwner,bool IsMember,bool HasPending,
        bool Authenticated,bool Readable,Guid? OwnerId,string? OwnerFirstName,string? OwnerLastName,string[] Tags,
        DateTimeOffset? CreatedAt,DateTimeOffset? UpdatedAt,string? Description,string? Problem,string? Beneficiaries);
}
