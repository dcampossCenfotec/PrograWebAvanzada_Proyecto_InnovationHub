using System.Text.Json;
using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

internal sealed record RequestDecisionValues(
    string Decision,
    string? Comment
);

internal static class RequestDecisionValidation
{
    internal static ServiceResult<RequestDecisionValues> Read(
        RequestDecisionDto input)
    {
        var fields = new Dictionary<string, string>(
            StringComparer.Ordinal
        );

        if (!input.IsObject)
        {
            fields["body"] = "Debe ser un objeto JSON.";

            return ServiceResult<RequestDecisionValues>.Failure(
                ParticipationValidation.InvalidFields(fields)
            );
        }

        foreach (var name in input.UnknownFields)
            fields[name] = "Este campo no está permitido.";

        var decision =
            RequestWriteValidation.String(input.Decision);

        if (decision is not ("accepted" or "rejected"))
            fields["decision"] =
                "Selecciona accepted o rejected.";

        string? comment = null;

        if (input.Comment.ValueKind is not
            (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            comment =
                RequestWriteValidation.String(input.Comment) ?? "";

            comment = ParticipationValidation.Trim(comment);

            if (comment.Length is < 1 or > 500)
            {
                fields["comment"] =
                    "Debe tener entre 1 y 500 caracteres o ser null.";
            }
        }

        if (fields.Count > 0)
        {
            return ServiceResult<RequestDecisionValues>.Failure(
                ParticipationValidation.InvalidFields(fields)
            );
        }

        return ServiceResult<RequestDecisionValues>.Success(
            new RequestDecisionValues(decision!, comment)
        );
    }
}
