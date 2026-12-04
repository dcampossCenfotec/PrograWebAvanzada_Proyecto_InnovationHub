using System.Text.Json;

namespace InnovationHub.ServidorNet.Infraestructura;

// Equivale al parseo JSON previo a las rutas de Express; no valida reglas del dominio.
public sealed class JsonBodyMiddleware(RequestDelegate next)
{
    public const int MaximumBodyBytes = 100 * 1024;
    internal const string ParsedBodyKey = "InnovationHub.ParsedJsonBody";

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var mediaType = request.ContentType?.Split(';', 2)[0].Trim();
        if (!string.Equals(mediaType, "application/json", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }
        if (request.ContentLength > MaximumBodyBytes)
        {
            await TooLarge(context);
            return;
        }

        var original = request.Body;
        await using var buffered = new MemoryStream();
        var bytes = new byte[8192];
        while (true)
        {
            var count = await original.ReadAsync(bytes, context.RequestAborted);
            if (count == 0) break;
            if (buffered.Length + count > MaximumBodyBytes)
            {
                await TooLarge(context);
                return;
            }
            await buffered.WriteAsync(bytes.AsMemory(0, count), context.RequestAborted);
        }
        buffered.Position = 0;
        if (buffered.Length == 0)
        {
            await next(context);
            return;
        }
        JsonDocument document;
        try
        {
            document = await JsonDocument.ParseAsync(buffered, cancellationToken: context.RequestAborted);
            if (document.RootElement.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
            {
                document.Dispose();
                await Invalid(context);
                return;
            }
        }
        catch (JsonException)
        {
            await Invalid(context);
            return;
        }

        using (document)
        {
            buffered.Position = 0;
            request.Body = buffered;
            context.Items[ParsedBodyKey] = document.RootElement;
            try { await next(context); }
            finally
            {
                context.Items.Remove(ParsedBodyKey);
                request.Body = original;
            }
        }
    }

    private static Task Invalid(HttpContext context) => ApiErrors.WriteAsync(context, 400,
        ApiErrors.Response("INVALID_JSON", "El cuerpo de la solicitud no contiene JSON válido."));

    private static Task TooLarge(HttpContext context) => ApiErrors.WriteAsync(context, 400,
        ApiErrors.Response("INVALID_JSON", "El cuerpo JSON excede el tamaño permitido."));
}
