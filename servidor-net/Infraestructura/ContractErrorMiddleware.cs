namespace InnovationHub.ServidorNet.Infraestructura;

public sealed class ContractErrorMiddleware(RequestDelegate next, ILogger<ContractErrorMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión; no intentar escribir una respuesta nueva.
        }
        catch (BadHttpRequestException error) when (!context.Response.HasStarted)
        {
            var (status, body) = ApiErrors.ForStatus(error.StatusCode);
            await ApiErrors.WriteAsync(context, status, body);
        }
        catch (Exception) when (!context.Response.HasStarted)
        {
            // No registrar Exception/Message: pueden contener SQL, cadenas o datos de entrada.
            logger.LogError("Fallo interno de solicitud {RequestId}.", context.TraceIdentifier);
            var (status, body) = ApiErrors.ForStatus(500);
            await ApiErrors.WriteAsync(context, status, body);
        }
    }
}
