using System.Text.Json;
using System.Text.RegularExpressions;
using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record InitiativeWriteValues(string Title,string Type,string Summary,string Description,string Problem,
    string Beneficiaries,string CategoryId,Guid[] SkillIds,int EstimatedMembers,string Visibility,string[] Tags);

internal static partial class InitiativeWriteValidation
{
    internal static ServiceResult<InitiativeWriteValues> Read(InitiativeWriteDto input)
    {
        var fields=new Dictionary<string,string>(StringComparer.Ordinal);
        if(!input.IsObject)return Failure(new Dictionary<string,string>{["body"]="Debe ser un objeto JSON."});
        foreach(var name in input.UnknownFields)fields[name]="Este campo no está permitido.";
        var title=Text(input.Title,"title",5,100,fields);
        var summary=Text(input.Summary,"summary",15,240,fields);
        var description=Text(input.Description,"description",20,2000,fields);
        var problem=Text(input.Problem,"problem",10,500,fields);
        var beneficiaries=Text(input.Beneficiaries,"beneficiaries",3,150,fields);
        var type=String(input.Type);
        if(type is not ("idea" or "need" or "challenge"))fields["type"]="Selecciona un tipo válido.";
        var category=String(input.CategoryId);
        if(category is null||!CategoryPattern().IsMatch(category))fields["categoryId"]="Selecciona una categoría válida.";
        var visibility=String(input.Visibility);
        if(visibility is not ("public" or "institutional" or "restricted" or "private"))fields["visibility"]="Selecciona una visibilidad válida.";
        var estimate=input.EstimatedMembers.ValueKind==JsonValueKind.Number&&input.EstimatedMembers.TryGetDouble(out var number)?number:double.NaN;
        if(!double.IsFinite(estimate)||estimate!=Math.Truncate(estimate)||estimate is <1 or >100)
            fields["estimatedMembers"]="Debe ser un entero entre 1 y 100.";
        var skills=Skills(input.SkillIds,fields);var tags=Tags(input.Tags,fields);
        return fields.Count>0?Failure(fields):ServiceResult<InitiativeWriteValues>.Success(new(title,type!,summary,description,problem,
            beneficiaries,category!,skills,(int)estimate,visibility!,tags));
    }
    internal static ServiceError Error(IReadOnlyDictionary<string,string> fields)=>new(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",fields);
    private static ServiceResult<InitiativeWriteValues> Failure(IReadOnlyDictionary<string,string> fields)=>ServiceResult<InitiativeWriteValues>.Failure(Error(fields));
    private static string? String(JsonElement value)=>value.ValueKind==JsonValueKind.String?value.GetString():null;
    private static string Text(JsonElement value,string field,int min,int max,Dictionary<string,string> errors)
    {
        if(String(value) is not {} text){errors[field]="Debe ser texto.";return "";}
        text=Trim(text);if(text.Length<min||text.Length>max)errors[field]=$"Debe tener entre {min} y {max} caracteres.";return text;
    }
    private static Guid[] Skills(JsonElement input,Dictionary<string,string> errors)
    {
        if(input.ValueKind!=JsonValueKind.Array){errors["skillIds"]="Debe ser un arreglo.";return [];}
        if(input.GetArrayLength() is <1 or >10){errors["skillIds"]="Debe contener entre 1 y 10 competencias.";return [];}
        var ids=new List<Guid>();var seen=new HashSet<Guid>();
        foreach(var element in input.EnumerateArray())
        {
            if(!ContractId.TryParse(String(element),out var id)){errors["skillIds"]="Cada competencia debe usar un UUID válido.";return [];}
            if(!seen.Add(id)){errors["skillIds"]="No se permiten competencias duplicadas.";return [];}
            ids.Add(id);
        }
        return ids.ToArray();
    }
    private static string[] Tags(JsonElement input,Dictionary<string,string> errors)
    {
        if(input.ValueKind!=JsonValueKind.Array){errors["tags"]="Debe ser un arreglo.";return [];}
        if(input.GetArrayLength()>10){errors["tags"]="Acepta como máximo 10 etiquetas.";return [];}
        var tags=new List<string>();var seen=new HashSet<string>(StringComparer.Ordinal);
        foreach(var element in input.EnumerateArray())
        {
            var tag=String(element) is {} value?Trim(value):null;
            if(tag is null||tag.Length is <1 or >40){errors["tags"]="Cada etiqueta debe tener entre 1 y 40 caracteres.";return [];}
            if(!seen.Add(InitiativeSearch.Normalize(tag))){errors["tags"]="No se permiten etiquetas duplicadas.";return [];}
            tags.Add(tag);
        }
        return tags.ToArray();
    }
    // ECMAScript trim: incluye BOM y no elimina NEXT LINE (U+0085).
    private static string Trim(string value)
    {
        var start=0;var end=value.Length;
        while(start<end&&Whitespace(value[start]))start++;
        while(end>start&&Whitespace(value[end-1]))end--;
        return value[start..end];
    }
    private static bool Whitespace(char value)=>value is >= '\u0009' and <= '\u000D'
        or '\u0020' or '\u00A0' or '\u1680' or >= '\u2000' and <= '\u200A'
        or '\u2028' or '\u2029' or '\u202F' or '\u205F' or '\u3000' or '\uFEFF';
    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$",RegexOptions.CultureInvariant)]
    private static partial Regex CategoryPattern();
}
