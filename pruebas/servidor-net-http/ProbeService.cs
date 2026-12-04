using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Servicios;

namespace InnovationHub.VerificacionHttp;

// Solo fixture del ejecutable de verificación; no forma parte del servidor publicado.
public sealed record ProbeInput(string? Name, int? Count = null);
public sealed record ProbeDto(Guid Id, string? Name, int? Count, DateTimeOffset CreatedAt, DateTime UpdatedAt);

public sealed class ProbeService
{
    public ServiceResult<ProbeDto> Create(ProbeInput input) => ServiceResult<ProbeDto>.Success(
        new ProbeDto(Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa"), input.Name, input.Count,
            DateTimeOffset.Parse("2026-12-04T12:34:56.1234567-06:00"),
            new DateTime(2026, 12, 4, 18, 34, 56, 123, DateTimeKind.Utc)));

    public ServiceResult<bool> Remove() => ServiceResult<bool>.Success(true);

    public ServiceResult<PagedResponse<ProbeDto>> Page(IReadOnlyDictionary<string, string[]> query)
    {
        var page = QueryValidation.ReadPage(query, ["page", "size"]);
        if (page.Error is { } error) return ServiceResult<PagedResponse<ProbeDto>>.Failure(error);
        return ServiceResult<PagedResponse<ProbeDto>>.Success(new PagedResponse<ProbeDto>([],
            new PaginationDto(page.Value!.Page, page.Value.Size, 0, 0)));
    }

    public ServiceResult<ProbeDto> Failure(string kind) => ServiceResult<ProbeDto>.Failure(kind switch
    {
        "auth" => new(ServiceErrorKind.Authentication, "AUTHENTICATION_REQUIRED", "Se requiere una sesión válida."),
        "forbidden" => new(ServiceErrorKind.Forbidden, "FORBIDDEN", "No tiene permiso para realizar esta acción."),
        "missing" => new(ServiceErrorKind.NotFound, "NOT_FOUND", "No se encontró el recurso solicitado."),
        "conflict" => new(ServiceErrorKind.Conflict, "STATE_CONFLICT", "El recurso cambió y la operación ya no es válida."),
        _ => new(ServiceErrorKind.Validation, "VALIDATION_ERROR", "Revisa los campos indicados.",
            new Dictionary<string, string> { ["name"] = "Debe ser texto." }),
    });
}
