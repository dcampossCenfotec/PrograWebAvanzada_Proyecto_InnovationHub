using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api/initiatives/{id}/members")]
public sealed class MembersController(
    RequestsService requests,
    CurrentActor actor
) : ContractControllerBase
{
    [OptionalSession]
    [HttpGet]
    public async Task<ActionResult<
        PagedResponse<MembershipDto>>> List(
            string id,
            CancellationToken ct)
    {
        return FromPagedResult(
            await requests.ListMembersAsync(
                id,
                actor.Value?.UserId,
                ContractQuery.Read(Request),
                ct
            )
        );
    }

    [RequireSession]
    [HttpDelete("{userId}")]
    public async Task<ActionResult<
        DataResponse<bool>>> Remove(
            string id,
            string userId,
            CancellationToken ct)
    {
        var hasBody = HttpContext.Features
            .Get<IHttpRequestBodyDetectionFeature>()?.CanHaveBody
            ?? (
                Request.ContentLength > 0 ||
                Request.Headers.ContainsKey("Transfer-Encoding")
            );

        return FromResult(
            await requests.RemoveMemberAsync(
                id,
                userId,
                actor.Require().UserId,
                ContractQuery.Read(Request),
                hasBody,
                ct
            ),
            StatusCodes.Status204NoContent
        );
    }
}
