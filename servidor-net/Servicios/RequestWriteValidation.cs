using System.Text.Json;
using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record RequestWriteValues(
    string Message,
    Guid OfferedSkillId,
    string Role,
    string Availability
);

internal static class RequestWriteValidation
{
    internal static ServiceResult<RequestWriteValues> Read(
        RequestWriteDto input)
    {
        var fields = new Dictionary<string, string>(
            StringComparer.Ordinal
        );

        if (!input.IsObject)
        {
            fields["body"] = "Debe ser un objeto JSON.";

            return ServiceResult<RequestWriteValues>.Failure(
                ParticipationValidation.InvalidFields(fields)
            );
        }

        foreach (var name in input.UnknownFields)
            fields[name] = "Este campo no está permitido.";

        var message = String(input.Message);
        var role = String(input.Role);
        var availability = String(input.Availability);
        var offeredSkill = String(input.OfferedSkillId);

        message = message is null
            ? ""
            : ParticipationValidation.Trim(message);

        role = role is null
            ? ""
            : ParticipationValidation.Trim(role);

        if (message.Length is < 15 or > 500)
            fields["message"] =
                "Debe tener entre 15 y 500 caracteres.";

        if (role.Length is < 3 or > 100)
            fields["role"] =
                "Debe tener entre 3 y 100 caracteres.";

        if (!ContractId.TryParse(offeredSkill, out var skillId))
            fields["offeredSkillId"] =
                "Selecciona una competencia válida.";

        if (availability is not ("low" or "medium" or "high"))
            fields["availability"] =
                "Selecciona una disponibilidad válida.";

        if (fields.Count > 0)
        {
            return ServiceResult<RequestWriteValues>.Failure(
                ParticipationValidation.InvalidFields(fields)
            );
        }

        return ServiceResult<RequestWriteValues>.Success(
            new RequestWriteValues(
                message,
                skillId,
                role,
                availability!
            )
        );
    }

    internal static string? String(JsonElement value)
        => value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    internal static ServiceError InvalidSkill()
        => ParticipationValidation.InvalidFields(
            new Dictionary<string, string>
            {
                ["offeredSkillId"] =
                    "La competencia debe estar activa y pertenecer a tu perfil."
            }
        );
}
