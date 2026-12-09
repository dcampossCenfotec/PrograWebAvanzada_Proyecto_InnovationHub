using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

public sealed partial class RequestsController
{
    [HttpPost("{id}/decision")]
    public async Task<ActionResult<
        DataResponse<RequestDecisionResultDto>>> Decide(
            string id,
            RequestDecisionDto input,
            CancellationToken ct)
    {
        return FromResult(
            await requests.DecideAsync(
                id,
                actor.Require().UserId,
                input,
                ContractQuery.Read(Request),
                ct
            )
        );
    }
}
