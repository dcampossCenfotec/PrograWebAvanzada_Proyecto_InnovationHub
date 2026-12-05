using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api/initiatives")]
public sealed class InitiativesController(IInitiativeQueriesService initiatives,CurrentActor actor):ContractControllerBase
{
    [OptionalSession,HttpGet]
    public async Task<ActionResult<PagedResponse<InitiativeDto>>> List(CancellationToken cancellationToken)
        =>FromPagedResult(await initiatives.ListAsync(ContractQuery.Read(Request),actor.Value?.UserId,false,cancellationToken));
    [RequireSession,HttpGet("mine")]
    public async Task<ActionResult<PagedResponse<InitiativeDto>>> Mine(CancellationToken cancellationToken)
        =>FromPagedResult(await initiatives.ListAsync(ContractQuery.Read(Request),actor.Require().UserId,true,cancellationToken));
    [OptionalSession,HttpGet("{id}")]
    public async Task<ActionResult<DataResponse<InitiativeDto>>> Get(string id,CancellationToken cancellationToken)
        =>FromResult(await initiatives.GetAsync(id,ContractQuery.Read(Request),actor.Value?.UserId,cancellationToken));
}
