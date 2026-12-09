using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[RequireSession]
[Route("api/requests")]
public sealed partial class RequestsController
    : ContractControllerBase
{
    private readonly RequestsService requests;
    private readonly CurrentActor actor;

    public RequestsController(
        RequestsService requests,
        CurrentActor actor)
    {
        this.requests = requests;
        this.actor = actor;
    }

    [HttpGet]
    public async Task<ActionResult<
        PagedResponse<ParticipationRequestDto>>> List(
            CancellationToken ct)
        => FromPagedResult(
            await requests.ListAsync(
                ContractQuery.Read(Request),
                actor.Require().UserId,
                ct
            )
        );

    [HttpGet("{id}")]
    public async Task<ActionResult<
        DataResponse<ParticipationRequestDto>>> Get(
            string id,
            CancellationToken ct)
        => FromResult(
            await requests.GetAsync(
                id,
                ContractQuery.Read(Request),
                actor.Require().UserId,
                ct
            )
        );
}
