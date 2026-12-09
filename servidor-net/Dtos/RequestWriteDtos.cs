using System.Text.Json;
using System.Text.Json.Serialization;

namespace InnovationHub.ServidorNet.Dtos;

public abstract record ParticipationInputDto
{
    public bool IsObject { get; init; } = true;

    public string[] UnknownFields { get; init; } = [];
}

public abstract record RequestWriteDto(
    JsonElement Message,
    JsonElement OfferedSkillId,
    JsonElement Role,
    JsonElement Availability
) : ParticipationInputDto;

[JsonConverter(typeof(CreateRequestInputConverter))]
public sealed record CreateRequestDto(
    JsonElement Message,
    JsonElement OfferedSkillId,
    JsonElement Role,
    JsonElement Availability
) : RequestWriteDto(
    Message,
    OfferedSkillId,
    Role,
    Availability
);

[JsonConverter(typeof(UpdateRequestInputConverter))]
public sealed record UpdateRequestDto(
    JsonElement Message,
    JsonElement OfferedSkillId,
    JsonElement Role,
    JsonElement Availability
) : RequestWriteDto(
    Message,
    OfferedSkillId,
    Role,
    Availability
);

public abstract class ParticipationInputConverter<T>
    : JsonConverter<T>
    where T : ParticipationInputDto
{
    protected abstract string[] Names { get; }

    protected abstract T Construct(JsonElement[] values);

    public override T Read(
        ref Utf8JsonReader reader,
        Type type,
        JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);

        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            return Construct(new JsonElement[Names.Length])
                with { IsObject = false };
        }

        var values = Names.Select(name =>
            root.TryGetProperty(name, out var value)
                ? value.Clone()
                : default
        ).ToArray();

        return Construct(values) with
        {
            UnknownFields = root.EnumerateObject()
                .Select(property => property.Name)
                .Where(name =>
                    !Names.Contains(name, StringComparer.Ordinal))
                .Distinct()
                .ToArray()
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        T value,
        JsonSerializerOptions options)
    {
        throw new NotSupportedException(
            "DTO exclusivo de entrada."
        );
    }
}

public sealed class CreateRequestInputConverter
    : ParticipationInputConverter<CreateRequestDto>
{
    protected override string[] Names =>
        ["message", "offeredSkillId", "role", "availability"];

    protected override CreateRequestDto Construct(JsonElement[] values)
        => new(values[0], values[1], values[2], values[3]);
}

public sealed class UpdateRequestInputConverter
    : ParticipationInputConverter<UpdateRequestDto>
{
    protected override string[] Names =>
        ["message", "offeredSkillId", "role", "availability"];

    protected override UpdateRequestDto Construct(JsonElement[] values)
        => new(values[0], values[1], values[2], values[3]);
}
