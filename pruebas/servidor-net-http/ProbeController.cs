using InnovationHub.ServidorNet.Controllers;
using InnovationHub.ServidorNet.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.VerificacionHttp;

// Se agrega como ApplicationPart solo en el host de pruebas, nunca en Program.cs.
[Route("__verification/probe")]
public sealed class ProbeController(ProbeService service) : ContractControllerBase
{
    [HttpPost]
    public ActionResult<DataResponse<ProbeDto>> Create([FromBody] ProbeInput input) =>
        FromResult(service.Create(input), 201, "/__verification/probe/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa");

    [HttpDelete]
    public ActionResult<DataResponse<bool>> Remove() => FromResult(service.Remove(), 204);

    [HttpGet("page")]
    public ActionResult<PagedResponse<ProbeDto>> Page() => FromPagedResult(service.Page(
        Request.Query.ToDictionary(p => p.Key, p => p.Value.Select(value => value ?? "").ToArray(),
            StringComparer.Ordinal)));

    [HttpGet("outcome/{kind}")]
    public ActionResult<DataResponse<ProbeDto>> Failure(string kind) => FromResult(service.Failure(kind));
}
