using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Servicios;

namespace InnovationHub.ServidorNet.Infraestructura;

public static class ApiErrors
{
    public static ErrorResponse Response(string code, string message,
        IReadOnlyDictionary<string, string>? fields = null) =>
        new(new ErrorDto(code, message, fields ?? new Dictionary<string, string>()));

    public static int Status(ServiceErrorKind kind) => kind switch
    {
        ServiceErrorKind.Validation or ServiceErrorKind.InvalidJson or ServiceErrorKind.InvalidQuery => 400,
        ServiceErrorKind.Authentication => 401,
        ServiceErrorKind.Forbidden => 403,
        ServiceErrorKind.NotFound => 404,
        ServiceErrorKind.Conflict => 409,
        _ => 500,
    };

    public static (int Status, ErrorResponse Body) ForStatus(int status) => status switch
    {
        400 => (400, Response("VALIDATION_ERROR", "Revisa los campos indicados.")),
        401 => (401, Response("AUTHENTICATION_REQUIRED", "Se requiere una sesión válida.")),
        403 => (403, Response("FORBIDDEN", "No tiene permiso para realizar esta acción.")),
        404 or 405 => (404, Response("NOT_FOUND", "No se encontró el recurso solicitado.")),
        409 => (409, Response("STATE_CONFLICT", "El recurso cambió y la operación ya no es válida.")),
        413 => (400, Response("INVALID_JSON", "El cuerpo JSON excede el tamaño permitido.")),
        415 => (400, Response("VALIDATION_ERROR", "Revisa los campos indicados.",
            new Dictionary<string, string> { ["body"] = "El cuerpo debe contener un objeto JSON válido." })),
        _ => (500, Response("INTERNAL_ERROR", "No fue posible completar la operación.")),
    };

    public static Task WriteAsync(HttpContext context, int status, ErrorResponse body)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(body, context.RequestAborted);
    }
}
