using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api/health")]
public sealed class HealthController(IHealthService service) : ContractControllerBase
{
    [HttpGet]
    public ActionResult<DataResponse<HealthDto>> Get() => FromResult(service.GetStatus());
}
