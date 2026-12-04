using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface ICatalogService
{
    Task<ServiceResult<IReadOnlyList<CategoryDto>>> CategoriesAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken);
    Task<ServiceResult<PagedResponse<SkillDto>>> SkillsAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken);
}

public sealed class CatalogService(InnovationHubContext context):ICatalogService
{
    internal const string Binary="Latin1_General_100_BIN2";
    public async Task<ServiceResult<IReadOnlyList<CategoryDto>>> CategoriesAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken)
    {
        var fields=QueryValidation.ValidateNames(query,[]);
        if(fields.Count>0)return ServiceResult<IReadOnlyList<CategoryDto>>.Failure(ProfileValidation.QueryError(fields));
        var data=await context.Categories.AsNoTracking().Where(c=>c.Active)
            .OrderBy(c=>EF.Functions.Collate(c.NameNormalized,Binary)).ThenBy(c=>c.Id)
            .Select(c=>new CategoryDto(c.Id,c.Name)).ToListAsync(cancellationToken);
        return ServiceResult<IReadOnlyList<CategoryDto>>.Success(data);
    }
    public async Task<ServiceResult<PagedResponse<SkillDto>>> SkillsAsync(IReadOnlyDictionary<string,string[]> query,CancellationToken cancellationToken)
    {
        var validated=ProfileValidation.Skills(query);
        if(validated.Error is {} error)return ServiceResult<PagedResponse<SkillDto>>.Failure(error);
        var input=validated.Value!;
        var source=context.Skills.AsNoTracking().Where(s=>s.Active);
        if(input.Q is {} q)source=source.Where(s=>s.NameNormalized.Contains(q));
        var total=await source.LongCountAsync(cancellationToken);
        var data=input.Page.Offset>=total?[]:await source.OrderBy(s=>EF.Functions.Collate(s.NameNormalized,Binary))
            .ThenBy(s=>s.Id.ToString()).Skip(checked((int)input.Page.Offset)).Take(input.Page.Size)
            .Select(s=>new SkillDto(s.Id,s.Name)).ToListAsync(cancellationToken);
        return ServiceResult<PagedResponse<SkillDto>>.Success(new(data,Pagination(input.Page,total)));
    }
    internal static PaginationDto Pagination(PageQuery page,long total)=>new(page.Page,page.Size,total,
        total/page.Size+(total%page.Size==0?0:1));
}
