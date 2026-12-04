using System.Globalization;

namespace InnovationHub.ServidorNet.Servicios;

public sealed record PageQuery(long Page, int Size, long Offset);

public static class QueryValidation
{
    public const long MaximumSafeInteger = 9_007_199_254_740_991;

    public static Dictionary<string, string> ValidateNames(
        IReadOnlyDictionary<string, string[]> query, IReadOnlyCollection<string> allowed)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, values) in query)
        {
            if (!allowed.Contains(key, StringComparer.Ordinal))
                fields[key] = "Este parámetro no está permitido.";
            else if (values.Length != 1)
                fields[key] = "Debe enviarse una sola vez.";
        }
        return fields;
    }

    public static ServiceResult<PageQuery> ReadPage(
        IReadOnlyDictionary<string, string[]> query, IReadOnlyCollection<string> allowed)
    {
        var fields = ValidateNames(query, allowed);
        long Read(string key, long fallback, long maximum)
        {
            if (!query.TryGetValue(key, out var values) || values.Length != 1) return fallback;
            var value = values[0];
            if (value.Length == 0 || value[0] is < '1' or > '9'
                || !long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed)
                || parsed > maximum)
            {
                fields[key] = $"Debe ser un entero entre 1 y {maximum}.";
                return fallback;
            }
            return parsed;
        }
        var page = Read("page", 1, MaximumSafeInteger);
        var size = (int)Read("size", 12, 50);
        var offset = (page - 1) * size;
        if (offset > MaximumSafeInteger)
            fields["page"] = "La página excede el rango de desplazamiento seguro.";
        return fields.Count == 0
            ? ServiceResult<PageQuery>.Success(new PageQuery(page, size, offset))
            : ServiceResult<PageQuery>.Failure(new ServiceError(ServiceErrorKind.InvalidQuery,
                "INVALID_QUERY", "Revisa los parámetros de consulta.", fields));
    }
}
