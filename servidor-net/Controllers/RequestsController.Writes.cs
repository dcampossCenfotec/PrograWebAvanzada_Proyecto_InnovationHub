using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

public sealed partial class RequestsController
{
    [HttpPost("/api/initiatives/{id}/requests")]
    public async Task<ActionResult<
        DataResponse<ParticipationRequestDto>>> Create(
            string id,
            CreateRequestDto input,
            CancellationToken ct)
    {
        var result = await requests.CreateAsync(
            id,
            actor.Require().UserId,
            input,
            ContractQuery.Read(Request),
            ct
        );

        return FromResult(
            result,
            StatusCodes.Status201Created,
            result.Value is { } value
                ? $"/api/requests/{value.Id}"
                : null
        );
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<
        DataResponse<ParticipationRequestDto>>> Update(
            string id,
            UpdateRequestDto input,
            CancellationToken ct)
    {
        return FromResult(
            await requests.UpdateAsync(
                id,
                actor.Require().UserId,
                input,
                ContractQuery.Read(Request),
                ct
            )
        );
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<
        DataResponse<ParticipationRequestDto>>> Cancel(
            string id,
            CancellationToken ct)
    {
        return FromResult(
            await requests.CancelAsync(
                id,
                actor.Require().UserId,
                ContractQuery.Read(Request),
                HasBody(),
                ct
            )
        );
    }

    private bool HasBody()
        => HttpContext.Features
            .Get<IHttpRequestBodyDetectionFeature>()?.CanHaveBody
            ?? (
                Request.ContentLength > 0 ||
                Request.Headers.ContainsKey("Transfer-Encoding")
            );
}
