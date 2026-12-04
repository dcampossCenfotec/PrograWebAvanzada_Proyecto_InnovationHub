namespace InnovationHub.ServidorNet.Infraestructura;

internal static class ContractQuery
{
    internal static IReadOnlyDictionary<string,string[]> Read(HttpRequest request) => request.Query
        .ToDictionary(p=>p.Key,p=>p.Value.Select(v=>v??"").ToArray(),StringComparer.Ordinal);
}
