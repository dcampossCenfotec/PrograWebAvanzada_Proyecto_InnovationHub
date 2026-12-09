using System.Globalization;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record ParticipationQuery(
    PageQuery Page,
    string? Scope,
    Guid? InitiativeId,
    string? State,
    Guid? Skill,
    string? Role,
    DateTimeOffset? From,
    DateTimeOffset? To,
    string Sort,
    bool Descending
);

internal static class ParticipationValidation
{
    internal const string RoleCollation = "Latin1_General_100_CI_AS_SC";

    internal static ServiceResult<ParticipationQuery> ReadQuery(
        IReadOnlyDictionary<string, string[]> query,
        bool members = false)
    {
        string[] allowed = members
            ? ["skill", "role", "page", "size", "sort", "order"]
            : ["scope", "initiativeId", "state", "skill", "role",
               "from", "to", "page", "size", "sort", "order"];

        var page = QueryValidation.ReadPage(query, allowed);

        var fields = page.Error?.Fields?
            .ToDictionary(p => p.Key, p => p.Value)
            ?? new Dictionary<string, string>(StringComparer.Ordinal);

        if (query.TryGetValue("page", out var pages) && pages.Length != 1)
            fields["page"] = $"Debe ser un entero entre 1 y {QueryValidation.MaximumSafeInteger}.";

        if (query.TryGetValue("size", out var sizes) && sizes.Length != 1)
            fields["size"] = "Debe ser un entero entre 1 y 50.";

        string? Value(string name)
            => allowed.Contains(name, StringComparer.Ordinal)
               && query.TryGetValue(name, out var values)
               && values.Length == 1
                ? values[0]
                : null;

        Guid? Id(string name)
        {
            var value = Value(name);

            if (value is null)
                return null;

            if (ContractId.TryParse(value, out var id))
                return id;

            fields[name] = "Debe ser un UUID válido.";
            return null;
        }

        DateTimeOffset? Date(string name)
        {
            var value = Value(name);

            if (value is null)
                return null;

            string[] formats =
            [
                "yyyy-MM-dd'T'HH:mm:ss'Z'",
                "yyyy-MM-dd'T'HH:mm:ss.f'Z'",
                "yyyy-MM-dd'T'HH:mm:ss.ff'Z'",
                "yyyy-MM-dd'T'HH:mm:ss.fff'Z'"
            ];

            if (DateTimeOffset.TryParseExact(
                    value,
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal |
                    DateTimeStyles.AdjustToUniversal,
                    out var date))
            {
                return date;
            }

            fields[name] = "Debe ser una fecha ISO 8601 UTC válida.";
            return null;
        }

        var scope = Value("scope");

        if (!members && scope is not ("mine" or "received"))
            fields["scope"] = "Selecciona un alcance válido.";

        var initiativeId = Id("initiativeId");
        var skill = Id("skill");
        var state = Value("state");

        if (state is not
            (null or "pending" or "accepted" or "rejected" or "cancelled"))
        {
            fields["state"] = "Selecciona un estado válido.";
        }

        var role = Value("role");

        if (role is not null)
        {
            role = Trim(role);

            if (role.Length is < 2 or > 100)
                fields["role"] = "Debe tener entre 2 y 100 caracteres.";
        }

        var from = Date("from");
        var to = Date("to");

        if (from.HasValue && to.HasValue && from.Value > to.Value)
            fields["to"] = "Debe ser posterior o igual a from.";

        var sort = Value("sort") ?? (members ? "joinedAt" : "createdAt");
        var order = Value("order") ?? (members ? "asc" : "desc");

        string[] sorts = members
            ? ["joinedAt", "firstName", "lastName", "role"]
            : ["createdAt", "updatedAt", "state"];

        if (!sorts.Contains(sort, StringComparer.Ordinal))
            fields["sort"] = "Selecciona un ordenamiento válido.";

        if (order is not ("asc" or "desc"))
            fields["order"] = "Selecciona una dirección válida.";

        if (fields.Count > 0)
        {
            return ServiceResult<ParticipationQuery>.Failure(
                new ServiceError(
                    ServiceErrorKind.InvalidQuery,
                    "INVALID_QUERY",
                    "Revisa los parámetros de consulta.",
                    fields
                )
            );
        }

        return ServiceResult<ParticipationQuery>.Success(
            new ParticipationQuery(
                page.Value!,
                scope,
                initiativeId,
                state,
                skill,
                role,
                from,
                to,
                sort,
                order == "desc"
            )
        );
    }

    internal static ServiceError? EmptyQuery(
        IReadOnlyDictionary<string, string[]> query)
    {
        if (query.Count == 0)
            return null;

        return new ServiceError(
            ServiceErrorKind.InvalidQuery,
            "INVALID_QUERY",
            "Revisa los parámetros de consulta.",
            query.Keys.ToDictionary(
                name => name,
                _ => "No se permiten parámetros.",
                StringComparer.Ordinal
            )
        );
    }

    internal static ServiceError? NoPayload(
        IReadOnlyDictionary<string, string[]> query,
        bool hasBody)
    {
        var queryError = EmptyQuery(query);

        if (queryError is not null)
            return queryError;

        return hasBody
            ? InvalidFields(new Dictionary<string, string>
            {
                ["body"] = "Esta operación no recibe cuerpo JSON."
            })
            : null;
    }

    internal static ServiceError InvalidId()
        => InvalidFields(new Dictionary<string, string>
        {
            ["id"] = "Debe ser un UUID válido."
        });

    internal static ServiceError InvalidFields(
        IReadOnlyDictionary<string, string> fields)
        => new(
            ServiceErrorKind.Validation,
            "VALIDATION_ERROR",
            "Revisa los campos indicados.",
            fields
        );

    internal static ServiceError NotFound()
        => new(
            ServiceErrorKind.NotFound,
            "NOT_FOUND",
            "No se encontró el recurso solicitado."
        );

    internal static ServiceError Forbidden()
        => new(
            ServiceErrorKind.Forbidden,
            "FORBIDDEN",
            "No tiene permiso para realizar esta acción."
        );

    internal static ServiceError StateConflict()
        => new(
            ServiceErrorKind.Conflict,
            "STATE_CONFLICT",
            "El recurso cambió y la operación ya no es válida."
        );

    internal static string Trim(string value)
    {
        var start = 0;
        var end = value.Length;

        while (start < end && IsWhitespace(value[start]))
            start++;

        while (end > start && IsWhitespace(value[end - 1]))
            end--;

        return value[start..end];
    }

    private static bool IsWhitespace(char value)
        => value is >= '\u0009' and <= '\u000D'
            or '\u0020'
            or '\u00A0'
            or '\u1680'
            or >= '\u2000' and <= '\u200A'
            or '\u2028'
            or '\u2029'
            or '\u202F'
            or '\u205F'
            or '\u3000'
            or '\uFEFF';
}
