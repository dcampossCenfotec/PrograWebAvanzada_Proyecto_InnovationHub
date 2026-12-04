using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface IUsersService
{
    Task<ServiceResult<PagedResponse<PublicUserDto>>> ListAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken);
    Task<ServiceResult<UserProfileDto>> GetAsync(string id,Guid actorId,CancellationToken cancellationToken);
    Task<ServiceResult<OwnUserDto>> UpdateAsync(Guid actorId,UpdateProfileDto input,CancellationToken cancellationToken);
}

public sealed class UsersService(InnovationHubContext context,TimeProvider clock):IUsersService
{
    private const string SearchCollation="Latin1_General_100_CI_AS_SC";
    public async Task<ServiceResult<PagedResponse<PublicUserDto>>> ListAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken)
    {
        var validated=ProfileValidation.Users(query);
        if(validated.Error is {} error)return ServiceResult<PagedResponse<PublicUserDto>>.Failure(error);
        var input=validated.Value!;
        var source=context.Users.AsNoTracking().Where(u=>u.Active);
        if(input.Q is {} q) source=source.Where(u=>EF.Functions.Collate(u.FirstName,SearchCollation).Contains(q)
            || EF.Functions.Collate(u.LastName,SearchCollation).Contains(q)
            || (u.Career!=null&&EF.Functions.Collate(u.Career,SearchCollation).Contains(q))
            || (u.Bio!=null&&EF.Functions.Collate(u.Bio,SearchCollation).Contains(q))
            || u.Interests.Any(i=>EF.Functions.Collate(i.Value,SearchCollation).Contains(q)));
        if(input.Skill is {} skill)source=source.Where(u=>u.UserSkills.Any(s=>s.SkillId==skill));
        if(input.Career is {} career)source=source.Where(u=>u.Career!=null&&EF.Functions.Collate(u.Career,SearchCollation)==career);
        if(input.Availability is {} availability)source=source.Where(u=>u.Availability==availability);
        var total=await source.LongCountAsync(cancellationToken);
        var data=input.Page.Offset>=total?[]:await Order(source,input).AsSingleQuery()
            .Skip(checked((int)input.Page.Offset)).Take(input.Page.Size).Select(UserProjection.Public)
            .ToListAsync(cancellationToken);
        return ServiceResult<PagedResponse<PublicUserDto>>.Success(new(data,CatalogService.Pagination(input.Page,total)));
    }

    public async Task<ServiceResult<UserProfileDto>> GetAsync(string id,Guid actorId,CancellationToken cancellationToken)
    {
        if(!ContractId.TryParse(id,out var userId))return ServiceResult<UserProfileDto>.Failure(new(ServiceErrorKind.Validation,
            "VALIDATION_ERROR","Revisa los campos indicados.",new Dictionary<string,string>{["id"]="Debe ser un UUID válido."}));
        var user=await context.Users.AsNoTracking().AsSingleQuery().Where(u=>u.Id==userId&&u.Active)
            .Select(UserProjection.Detail(actorId)).SingleOrDefaultAsync(cancellationToken);
        return user is null?ServiceResult<UserProfileDto>.Failure(NotFound()):ServiceResult<UserProfileDto>.Success(user);
    }

    public async Task<ServiceResult<OwnUserDto>> UpdateAsync(Guid actorId,UpdateProfileDto input,CancellationToken cancellationToken)
    {
        if(ProfileValidation.Profile(input) is {} error)return ServiceResult<OwnUserDto>.Failure(error);
        var skillIds=input.Skills!.Select(s=>Guid.Parse(s!.SkillId!)).ToArray();
        await using var transaction=await context.Database.BeginTransactionAsync(cancellationToken);
        if(await context.Skills.CountAsync(s=>s.Active&&skillIds.Contains(s.Id),cancellationToken)!=skillIds.Length)
            return ServiceResult<OwnUserDto>.Failure(new(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",
                new Dictionary<string,string>{["skills"]="Una o más competencias no existen o están inactivas."}));
        var user=await context.Users.Include(u=>u.UserSkills).Include(u=>u.Interests).AsSplitQuery()
            .SingleOrDefaultAsync(u=>u.Id==actorId&&u.Active,cancellationToken);
        if(user is null)return ServiceResult<OwnUserDto>.Failure(NotFound());
        user.FirstName=input.FirstName!.Trim();user.LastName=input.LastName!.Trim();user.MemberType=input.MemberType!;
        user.Career=input.Career?.Trim();user.Bio=input.Bio?.Trim();user.PortfolioUrl=input.PortfolioUrl?.Trim();
        user.Availability=input.Availability!;user.UpdatedAt=SessionService.UtcNow(clock);
        context.UserSkills.RemoveRange(user.UserSkills);
        context.UserInterests.RemoveRange(user.Interests);
        // Retirar posiciones previas antes de insertarlas; ambas fases son atómicas.
        await context.SaveChangesAsync(cancellationToken);
        context.UserSkills.AddRange(input.Skills!.Select((s,i)=>new UserSkill
            {UserId=actorId,SkillId=skillIds[i],Level=s!.Level!,Position=i}));
        context.UserInterests.AddRange(input.Interests!.Select((s,i)=>new UserInterest
            {UserId=actorId,Position=i,Value=s!.Trim(),NormalizedValue=ProfileValidation.Lower(s.Trim())}));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        var dto=await context.Users.AsNoTracking().AsSingleQuery().Where(u=>u.Id==actorId)
            .Select(UserProjection.Own).SingleAsync(cancellationToken);
        return ServiceResult<OwnUserDto>.Success(dto);
    }

    private static ServiceError NotFound()=>new(ServiceErrorKind.NotFound,"NOT_FOUND","No se encontró el recurso solicitado.");
    private static IOrderedQueryable<User> Order(IQueryable<User> source,UsersQuery input)
    {
        var ordered=(input.Sort,input.Descending) switch
        {
            ("firstName",false)=>source.OrderBy(u=>EF.Functions.Collate(u.FirstName,CatalogService.Binary)),
            ("firstName",true)=>source.OrderByDescending(u=>EF.Functions.Collate(u.FirstName,CatalogService.Binary)),
            ("lastName",false)=>source.OrderBy(u=>EF.Functions.Collate(u.LastName,CatalogService.Binary)),
            ("lastName",true)=>source.OrderByDescending(u=>EF.Functions.Collate(u.LastName,CatalogService.Binary)),
            ("career",false)=>source.OrderBy(u=>EF.Functions.Collate(u.Career!,CatalogService.Binary)),
            ("career",true)=>source.OrderByDescending(u=>EF.Functions.Collate(u.Career!,CatalogService.Binary)),
            ("createdAt",false)=>source.OrderBy(u=>u.CreatedAt),
            _=>source.OrderByDescending(u=>u.CreatedAt)
        };
        // SQL uniqueidentifier no tiene el mismo orden que el UUID textual de Mongo.
        return input.Descending?ordered.ThenByDescending(u=>u.Id.ToString()):ordered.ThenBy(u=>u.Id.ToString());
    }
}
