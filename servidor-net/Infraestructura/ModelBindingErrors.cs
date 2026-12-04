using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace InnovationHub.ServidorNet.Infraestructura;

internal static class ModelBindingErrors
{
    internal static IActionResult Create(ActionContext context)
    {
        var fields = new Dictionary<string, string>(StringComparer.Ordinal);
        var options = context.HttpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>()
            .Value.JsonSerializerOptions;

        // Ya se comprobó la sintaxis JSON: una propiedad no declarada es error de campo.
        if (context.HttpContext.Items.TryGetValue(JsonBodyMiddleware.ParsedBodyKey, out var body)
            && body is JsonElement { ValueKind: JsonValueKind.Object } element)
        {
            var parameter = context.ActionDescriptor.Parameters.FirstOrDefault(
                p => p.BindingInfo?.BindingSource == BindingSource.Body);
            if (parameter is not null)
            {
                var type = options.GetTypeInfo(parameter.ParameterType);
                if (type.Kind == System.Text.Json.Serialization.Metadata.JsonTypeInfoKind.Object)
                {
                    var names = type.Properties.Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
                    foreach (var property in element.EnumerateObject())
                        if (!names.Contains(property.Name))
                            fields[property.Name] = "Este campo no está permitido.";
                }
            }
        }
        if (fields.Count == 0)
        {
            foreach (var (key, entry) in context.ModelState)
            {
                if (entry?.Errors.Count is not > 0) continue;
                var field = key.TrimStart('$', '.');
                fields[string.IsNullOrEmpty(field) ? "body" : field] = "El valor no tiene el formato esperado.";
            }
        }
        if (fields.Count == 0) fields["body"] = "El cuerpo debe contener un objeto JSON válido.";
        return new BadRequestObjectResult(ApiErrors.Response("VALIDATION_ERROR",
            "Revisa los campos indicados.", fields));
    }
}
