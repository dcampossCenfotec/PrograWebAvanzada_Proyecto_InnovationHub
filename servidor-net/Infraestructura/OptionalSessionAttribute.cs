using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InnovationHub.ServidorNet.Infraestructura;

[AttributeUsage(AttributeTargets.Method)]
public sealed class OptionalSessionAttribute():TypeFilterAttribute(typeof(OptionalSessionAuthorizationFilter));

// Un encabezado presente pero inválido nunca degrada al actor a visitante.
public sealed class OptionalSessionAuthorizationFilter(ISessionService sessions,CurrentActor actor):IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if(!context.HttpContext.Request.Headers.ContainsKey("Authorization"))return;
        var result=await sessions.AuthenticateAsync(context.HttpContext.Request.Headers.Authorization.ToString(),
            context.HttpContext.RequestAborted);
        if(result.Error is {} error)
        {
            context.Result=new ObjectResult(ApiErrors.Response(error.Code,error.Message,error.Fields))
                {StatusCode=ApiErrors.Status(error.Kind)};
            return;
        }
        actor.Value=result.Value;
    }
}
