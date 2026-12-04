using System.Text.Json;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace InnovationHub.ServidorNet.Controllers;

[Route("api/auth")]
public sealed class AuthController(IAuthService auth, CurrentActor actor) : ContractControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<DataResponse<AuthSessionDto>>> Register(RegisterDto input, CancellationToken cancellationToken)
    {
        var result = await auth.RegisterAsync(input, cancellationToken);
        return FromResult(result, 201, $"/api/users/{result.Value?.User.Id}");
    }

    [HttpPost("login")]
    public async Task<ActionResult<DataResponse<AuthSessionDto>>> Login(LoginDto input, CancellationToken cancellationToken)
        => FromResult(await auth.LoginAsync(input, cancellationToken));

    [RequireSession, HttpGet("me")]
    public async Task<ActionResult<DataResponse<OwnUserDto>>> Me(CancellationToken cancellationToken)
        => FromResult(await auth.MeAsync(actor.Require().UserId, cancellationToken));

    [RequireSession, HttpPost("logout")]
    public async Task<ActionResult<DataResponse<bool>>> Logout(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
        => FromResult(await auth.LogoutAsync(actor.Require().SessionId, body, cancellationToken), 204);
}
