namespace InnovationHub.ServidorNet.Infraestructura;

// ASP.NET CORS omite permiso para un origen ajeno; Express además responde 403.
public sealed class OriginGuardMiddleware(RequestDelegate next, ClientOrigin allowed)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("Origin", out var origins)
            && (origins.Count != 1 || origins[0] != allowed.Value))
        {
            await ApiErrors.WriteAsync(context, 403,
                ApiErrors.Response("FORBIDDEN", "El origen de la solicitud no está permitido."));
            return;
        }
        await next(context);
    }
}
