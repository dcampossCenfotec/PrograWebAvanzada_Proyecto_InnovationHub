using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api/initiatives")]
public sealed class InitiativesController(IInitiativeQueriesService initiatives,IInitiativeWritesService writes,CurrentActor actor):ContractControllerBase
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
    [RequireSession,HttpPost]
    public async Task<ActionResult<DataResponse<InitiativeDto>>> Create(CreateInitiativeDto input,CancellationToken cancellationToken)
    {
        var result=await writes.CreateAsync(actor.Require().UserId,input,cancellationToken);
        return FromResult(result,StatusCodes.Status201Created,result.Value is {} value?$"/api/initiatives/{value.Id}":null);
    }
    [RequireSession,HttpPut("{id}")]
    public async Task<ActionResult<DataResponse<InitiativeDto>>> Update(string id,UpdateInitiativeDto input,CancellationToken cancellationToken)
        =>FromResult(await writes.UpdateAsync(id,actor.Require().UserId,input,cancellationToken));
}
