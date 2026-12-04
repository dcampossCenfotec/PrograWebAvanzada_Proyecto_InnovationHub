using System.Globalization;
using System.Text;
using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record UsersQuery(PageQuery Page, string? Q, Guid? Skill, string? Career,
    string? Availability, string Sort, bool Descending);
internal sealed record SkillsQuery(PageQuery Page, string? Q);

internal static class ProfileValidation
{
    internal static ServiceResult<UsersQuery> Users(IReadOnlyDictionary<string,string[]> query)
    {
        var page=QueryValidation.ReadPage(query,["q","skill","career","availability","page","size","sort","order"]);
        var fields=page.Error?.Fields?.ToDictionary(p=>p.Key,p=>p.Value)??[];
        var q=OptionalText(query,"q",2,100,fields);
        var career=OptionalText(query,"career",2,100,fields);
        Guid? skill=null;
        if(Single(query,"skill") is {} skillValue)
        {
            if(!ContractId.TryParse(skillValue,out var id)) fields["skill"]="Debe ser un UUID válido.";
            else skill=id;
        }
        var availability=Single(query,"availability");
        if(availability is not (null or "low" or "medium" or "high")) fields["availability"]="Selecciona una disponibilidad válida.";
        var sort=Single(query,"sort")??"lastName";
        var order=Single(query,"order")??"asc";
        if(sort is not ("firstName" or "lastName" or "career" or "createdAt")) fields["sort"]="Selecciona un ordenamiento válido.";
        if(order is not ("asc" or "desc")) fields["order"]="Selecciona una dirección válida.";
        return fields.Count>0?ServiceResult<UsersQuery>.Failure(QueryError(fields))
            :ServiceResult<UsersQuery>.Success(new(page.Value!,q,skill,career,availability,sort,order=="desc"));
    }

    internal static ServiceResult<SkillsQuery> Skills(IReadOnlyDictionary<string,string[]> query)
    {
        var page=QueryValidation.ReadPage(query,["q","page","size"]);
        var fields=page.Error?.Fields?.ToDictionary(p=>p.Key,p=>p.Value)??[];
        var q=OptionalText(query,"q",2,100,fields);
        return fields.Count>0?ServiceResult<SkillsQuery>.Failure(QueryError(fields))
            :ServiceResult<SkillsQuery>.Success(new(page.Value!,q is null?null:NormalizeCatalog(q)));
    }

    internal static ServiceError? Profile(UpdateProfileDto input)
    {
        var fields=new Dictionary<string,string>();
        Text(input.FirstName,"firstName",2,60,false,fields);
        Text(input.LastName,"lastName",2,80,false,fields);
        Text(input.Career,"career",2,120,true,fields);
        Text(input.Bio,"bio",1,600,true,fields);
        Text(input.PortfolioUrl,"portfolioUrl",1,2048,true,fields);
        if(input.MemberType is not ("student" or "professor" or "administrative" or "graduate" or "external"))
            fields["memberType"]="Selecciona un tipo de miembro válido.";
        if(input.Availability is not ("low" or "medium" or "high")) fields["availability"]="Selecciona una disponibilidad válida.";
        if(!string.IsNullOrEmpty(input.PortfolioUrl?.Trim()) && (!Uri.TryCreate(input.PortfolioUrl.Trim(),UriKind.Absolute,out var uri)
            || uri.Scheme is not ("http" or "https") || string.IsNullOrEmpty(uri.Host)))
            fields["portfolioUrl"]="Debe ser una URL HTTP(S) válida.";
        if(input.Interests is null) fields["interests"]="Debe ser un arreglo.";
        else if(input.Interests.Length>15) fields["interests"]="Acepta como máximo 15 intereses.";
        else
        {
            var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(var interest in input.Interests)
            {
                if(interest is null || interest.Trim().Length is <1 or >40)
                { fields["interests"]="Cada interés debe tener entre 1 y 40 caracteres.";break; }
                if(!seen.Add(Lower(interest.Trim())))
                { fields["interests"]="No se permiten intereses duplicados.";break; }
            }
        }
        if(input.Skills is null) fields["skills"]="Debe ser un arreglo.";
        else if(input.Skills.Length>20) fields["skills"]="Acepta como máximo 20 competencias.";
        else
        {
            var seen=new HashSet<Guid>();
            foreach(var skill in input.Skills)
            {
                if(skill is null || !ContractId.TryParse(skill.SkillId,out var id))
                { fields["skills"]="Cada competencia debe usar un UUID válido.";break; }
                if(skill.Level is not ("basic" or "intermediate" or "advanced"))
                { fields["skills"]="Cada competencia debe tener un nivel válido.";break; }
                if(!seen.Add(id)) { fields["skills"]="No se permiten competencias duplicadas.";break; }
            }
        }
        return fields.Count>0?new(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",fields):null;
    }

    internal static string Lower(string value)=>value.ToLower(CultureInfo.GetCultureInfo("es"));
    internal static string NormalizeCatalog(string value)=>Lower(string.Concat(value.Normalize(NormalizationForm.FormD)
        .Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)));
    internal static ServiceError QueryError(IReadOnlyDictionary<string,string> fields)=>new(ServiceErrorKind.InvalidQuery,
        "INVALID_QUERY","Revisa los parámetros de consulta.",fields);
    private static string? Single(IReadOnlyDictionary<string,string[]> query,string key)=>
        query.TryGetValue(key,out var values)&&values.Length==1?values[0]:null;
    private static string? OptionalText(IReadOnlyDictionary<string,string[]> query,string key,int minimum,int maximum,Dictionary<string,string> fields)
    {
        var value=Single(query,key);
        if(value is not null) Text(value,key,minimum,maximum,false,fields);
        return value?.Trim();
    }
    private static void Text(string? value,string field,int minimum,int maximum,bool nullable,Dictionary<string,string> fields)
    {
        if(value is null) { if(!nullable)fields[field]="Debe ser texto.";return; }
        if(value.Trim().Length<minimum||value.Trim().Length>maximum)
            fields[field]=$"Debe tener entre {minimum} y {maximum} caracteres.";
    }
}
