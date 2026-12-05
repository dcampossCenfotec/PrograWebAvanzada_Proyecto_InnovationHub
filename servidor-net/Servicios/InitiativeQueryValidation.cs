using System.Text.RegularExpressions;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record InitiativeQuery(PageQuery Page,string Sort,bool Descending,string? Q,string? Type,
    string? Category,Guid? Skill,string? State,bool? HasSpaces,Guid? OwnerId);

internal static partial class InitiativeQueryValidation
{
    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$",RegexOptions.CultureInvariant)]
    private static partial Regex CategoryPattern();

    internal static ServiceResult<InitiativeQuery> Read(IReadOnlyDictionary<string,string[]> query,bool mine)
    {
        string[] allowed=mine?["page","size","sort","order"]
            :["type","category","skill","q","state","hasSpaces","ownerId","page","size","sort","order"];
        var page=QueryValidation.ReadPage(query,allowed);
        var fields=page.Error?.Fields?.ToDictionary(p=>p.Key,p=>p.Value)??[];
        foreach(var (key,values) in query)
            if(allowed.Contains(key,StringComparer.Ordinal)&&values.Length!=1)fields[key]="Debe enviarse una sola vez como texto.";
        string? Value(string name)=>allowed.Contains(name,StringComparer.Ordinal)&&query.TryGetValue(name,out var v)&&v.Length==1?v[0]:null;
        var sort=Value("sort")??"createdAt";var order=Value("order")??"desc";
        var sorts=mine?new[]{"createdAt","updatedAt","title","state"}:new[]{"createdAt","updatedAt","title","memberCount"};
        if(!sorts.Contains(sort,StringComparer.Ordinal))fields["sort"]="Selecciona un ordenamiento válido.";
        if(order is not ("asc" or "desc"))fields["order"]="Selecciona una dirección válida.";
        var q=Value("q")?.Trim();
        if(q is not null&&q.Length is <2 or >100)fields["q"]="Debe tener entre 2 y 100 caracteres.";
        var type=Value("type");
        if(type is not (null or "idea" or "need" or "challenge"))fields["type"]="Selecciona un tipo válido.";
        var state=Value("state");
        if(state is not (null or "published" or "forming_team" or "converted"))fields["state"]="Selecciona un estado de catálogo válido.";
        var category=Value("category");
        if(category is not null&&!CategoryPattern().IsMatch(category))fields["category"]="Debe ser un ID de categoría válido.";
        Guid? Id(string name)
        {
            var value=Value(name);if(value is null)return null;
            if(ContractId.TryParse(value,out var id))return id;
            fields[name]="Debe ser un UUID válido.";return null;
        }
        var skill=Id("skill");var owner=Id("ownerId");var spaces=Value("hasSpaces");
        if(spaces is not (null or "true" or "false"))fields["hasSpaces"]="Debe ser true o false.";
        return fields.Count>0?ServiceResult<InitiativeQuery>.Failure(new(ServiceErrorKind.InvalidQuery,
            "INVALID_QUERY","Revisa los parámetros de consulta.",fields))
            :ServiceResult<InitiativeQuery>.Success(new(page.Value!,sort,order=="desc",q,type,category,skill,state,
                spaces is null?null:spaces=="true",owner));
    }
}
