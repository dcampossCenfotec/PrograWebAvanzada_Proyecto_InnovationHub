namespace InnovationHub.ServidorNet.Servicios;

public enum ServiceErrorKind
{
    Validation, InvalidJson, InvalidQuery, Authentication, Forbidden, NotFound, Conflict, Internal
}

public sealed record ServiceError(ServiceErrorKind Kind, string Code, string Message,
    IReadOnlyDictionary<string, string>? Fields = null);
