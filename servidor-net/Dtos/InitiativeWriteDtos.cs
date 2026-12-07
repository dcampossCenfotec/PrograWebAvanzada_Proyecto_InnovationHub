using System.Text.Json;
using System.Text.Json.Serialization;

namespace InnovationHub.ServidorNet.Dtos;

// Conservar tipo/presencia JSON permite errores de campo compatibles con Express,
// sin convertir números a texto ni confundir un campo ausente con null.
public abstract record InitiativeWriteDto(JsonElement Title,JsonElement Type,JsonElement Summary,JsonElement Description,JsonElement Problem,JsonElement Beneficiaries,JsonElement CategoryId,JsonElement SkillIds,JsonElement EstimatedMembers,JsonElement Visibility,JsonElement Tags)
{
    public bool IsObject {get;init;}=true;
    public string[] UnknownFields {get;init;}=[];
}

[JsonConverter(typeof(CreateInitiativeInputConverter))]
public sealed record CreateInitiativeDto(JsonElement Title,JsonElement Type,JsonElement Summary,JsonElement Description,JsonElement Problem,JsonElement Beneficiaries,JsonElement CategoryId,JsonElement SkillIds,JsonElement EstimatedMembers,JsonElement Visibility,JsonElement Tags):InitiativeWriteDto(Title,Type,Summary,Description,Problem,Beneficiaries,CategoryId,SkillIds,EstimatedMembers,Visibility,Tags);

[JsonConverter(typeof(UpdateInitiativeInputConverter))]
public sealed record UpdateInitiativeDto(JsonElement Title,JsonElement Type,JsonElement Summary,JsonElement Description,JsonElement Problem,JsonElement Beneficiaries,JsonElement CategoryId,JsonElement SkillIds,JsonElement EstimatedMembers,JsonElement Visibility,JsonElement Tags):InitiativeWriteDto(Title,Type,Summary,Description,Problem,Beneficiaries,CategoryId,SkillIds,EstimatedMembers,Visibility,Tags);

public abstract class InitiativeInputConverter<T>:JsonConverter<T> where T:InitiativeWriteDto
{
    private static readonly string[] Names=["title","type","summary","description","problem","beneficiaries","categoryId","skillIds","estimatedMembers","visibility","tags"];
    protected abstract T Construct(JsonElement[] values);
    public override T Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
    {
        using var document=JsonDocument.ParseValue(ref reader);var root=document.RootElement;
        if(root.ValueKind!=JsonValueKind.Object)return Construct(new JsonElement[Names.Length]) with {IsObject=false};
        return Construct(Names.Select(name=>root.TryGetProperty(name,out var value)?value.Clone():default).ToArray())
            with {UnknownFields=root.EnumerateObject().Select(p=>p.Name).Where(n=>!Names.Contains(n,StringComparer.Ordinal)).Distinct().ToArray()};
    }
    public override void Write(Utf8JsonWriter writer,T value,JsonSerializerOptions options)
        =>throw new NotSupportedException("DTO exclusivo de entrada; nunca se devuelve al cliente.");
}
public sealed class CreateInitiativeInputConverter:InitiativeInputConverter<CreateInitiativeDto>
{
    protected override CreateInitiativeDto Construct(JsonElement[] v)=>new(v[0],v[1],v[2],v[3],v[4],v[5],v[6],v[7],v[8],v[9],v[10]);
}
public sealed class UpdateInitiativeInputConverter:InitiativeInputConverter<UpdateInitiativeDto>
{
    protected override UpdateInitiativeDto Construct(JsonElement[] v)=>new(v[0],v[1],v[2],v[3],v[4],v[5],v[6],v[7],v[8],v[9],v[10]);
}
