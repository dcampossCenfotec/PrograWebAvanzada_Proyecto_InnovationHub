using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace InnovationHub.ServidorNet.Controllers;

[RequireSession,Route("api/users")]
public sealed class UsersController(IUsersService users,CurrentActor actor):ContractControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<PublicUserDto>>> List(CancellationToken cancellationToken)
        =>FromPagedResult(await users.ListAsync(ContractQuery.Read(Request),cancellationToken));
    [HttpGet("{id}")]
    public async Task<ActionResult<DataResponse<UserProfileDto>>> Get(string id,CancellationToken cancellationToken)
        =>FromResult(await users.GetAsync(id,actor.Require().UserId,cancellationToken));
    [HttpPut("me")]
    public async Task<ActionResult<DataResponse<OwnUserDto>>> Update(UpdateProfileDto input,CancellationToken cancellationToken)
        =>FromResult(await users.UpdateAsync(actor.Require().UserId,input,cancellationToken));
}
