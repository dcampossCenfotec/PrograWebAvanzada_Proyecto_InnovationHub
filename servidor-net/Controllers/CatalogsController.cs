using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api")]
public sealed class CatalogsController(ICatalogService catalogs):ContractControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<DataResponse<IReadOnlyList<CategoryDto>>>> Categories(CancellationToken cancellationToken)
        =>FromResult(await catalogs.CategoriesAsync(ContractQuery.Read(Request),cancellationToken));
    [HttpGet("skills")]
    public async Task<ActionResult<PagedResponse<SkillDto>>> Skills(CancellationToken cancellationToken)
        =>FromPagedResult(await catalogs.SkillsAsync(ContractQuery.Read(Request),cancellationToken));
}
