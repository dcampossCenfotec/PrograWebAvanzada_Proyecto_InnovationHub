using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InnovationHub.ServidorNet.Infraestructura;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireSessionAttribute() : TypeFilterAttribute(typeof(SessionAuthorizationFilter));

public sealed class SessionAuthorizationFilter(ISessionService sessions, CurrentActor actor) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var result = await sessions.AuthenticateAsync(context.HttpContext.Request.Headers.Authorization.ToString(),
            context.HttpContext.RequestAborted);
        if (result.Error is { } error)
        {
            context.Result = new ObjectResult(ApiErrors.Response(error.Code, error.Message, error.Fields))
                { StatusCode = ApiErrors.Status(error.Kind) };
            return;
        }
        actor.Value = result.Value;
    }
}
