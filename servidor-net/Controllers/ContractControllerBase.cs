using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[ApiController]
public abstract class ContractControllerBase : ControllerBase
{
    protected ActionResult<PagedResponse<T>> FromPagedResult<T>(ServiceResult<PagedResponse<T>> result)
    {
        if (result.Error is { } error)
            return StatusCode(ApiErrors.Status(error.Kind),
                ApiErrors.Response(error.Code, error.Message, error.Fields));
        return Ok(result.Value);
    }

    protected ActionResult<DataResponse<T>> FromResult<T>(ServiceResult<T> result,
        int successStatus = StatusCodes.Status200OK, string? location = null)
    {
        if (result.Error is { } error)
            return StatusCode(ApiErrors.Status(error.Kind),
                ApiErrors.Response(error.Code, error.Message, error.Fields));
        if (successStatus == StatusCodes.Status204NoContent) return NoContent();
        var body = new DataResponse<T>(result.Value!);
        return successStatus == StatusCodes.Status201Created
            ? Created(location ?? throw new ArgumentNullException(nameof(location)), body)
            : StatusCode(successStatus, body);
    }
}
