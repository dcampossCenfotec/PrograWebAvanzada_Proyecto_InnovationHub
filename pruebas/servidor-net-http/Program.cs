using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using InnovationHub.ServidorNet.Controllers;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Servicios;
using InnovationHub.VerificacionHttp;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

var passed = 0;
var ids = new HashSet<string>();
await using var healthy = await TestHost.StartAsync();

async Task Case(string label, Func<Task> action)
{
    await action();
    passed++;
    Console.WriteLine($"PASS {label}");
}
static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
async Task<JsonElement> Json(HttpResponseMessage response, int status)
{
    Check((int)response.StatusCode == status, $"HTTP esperado {status}; observado {(int)response.StatusCode}.");
    Check(response.Content.Headers.ContentType?.MediaType == "application/json", "La respuesta debe ser JSON.");
    Check(response.Headers.TryGetValues("X-Request-Id", out var values), "Falta X-Request-Id.");
    var id = values!.Single();
    Check(Guid.TryParseExact(id, "D", out _), "Request ID inválido.");
    Check(ids.Add(id), "Request ID reutilizado.");
    return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone();
}
async Task<JsonElement> Error(HttpResponseMessage response, int status, string code)
{
    var body = await Json(response, status);
    Check(body.EnumerateObject().Count() == 1 && body.TryGetProperty("error", out _), "Envelope de error distinto.");
    var error = body.GetProperty("error");
    Check(error.GetProperty("code").GetString() == code, "Código de error distinto.");
    Check(error.GetProperty("message").ValueKind == JsonValueKind.String, "Falta mensaje.");
    Check(error.GetProperty("fields").ValueKind == JsonValueKind.Object, "fields debe ser objeto.");
    var text = body.GetRawText();
    Check(!text.Contains("ProblemDetails") && !text.Contains("stack") && !text.Contains("SQL_SENTINEL"),
        "Se filtró información interna.");
    return error;
}

await Case("health: controller, servicio DI y record sin conexión SQL", async () =>
{
    using var response = await healthy.Client.GetAsync("/api/health");
    var body = await Json(response, 200);
    Check(body.GetProperty("data").GetProperty("status").GetString() == "ok", "Status incorrecto.");
    Check(body.GetProperty("data").GetProperty("service").GetString() == "innovation-hub-api", "Servicio incorrecto.");
    Check(!response.Headers.Contains("Access-Control-Allow-Origin"), "Sin Origin no debe emitirse permiso CORS.");
});
await Case("ruta desconocida usa 404 contractual", async () =>
{
    using var response = await healthy.Client.GetAsync("/api/desconocido");
    await Error(response, 404, "NOT_FOUND");
});
await Case("verbo sin ruta devuelve 404 como Express", async () =>
{
    using var response = await healthy.Client.PostAsync("/api/health", null);
    await Error(response, 404, "NOT_FOUND");
});
await Case("origen permitido conserva CORS y expone request ID", async () =>
{
    using var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
    request.Headers.Add("Origin", TestHost.Origin);
    using var response = await healthy.Client.SendAsync(request);
    await Json(response, 200);
    Check(response.Headers.GetValues("Access-Control-Allow-Origin").Single() == TestHost.Origin, "Origen no coincide.");
    Check(response.Headers.GetValues("Access-Control-Expose-Headers").Single().Contains("X-Request-Id",
        StringComparison.OrdinalIgnoreCase), "Request ID no expuesto.");
});
await Case("preflight permitido: 204 vacío y headers explícitos", async () =>
{
    using var request = new HttpRequestMessage(HttpMethod.Options, "/__verification/probe");
    request.Headers.Add("Origin", TestHost.Origin);
    request.Headers.Add("Access-Control-Request-Method", "PUT");
    request.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");
    using var response = await healthy.Client.SendAsync(request);
    Check(response.StatusCode == HttpStatusCode.NoContent, "Preflight debe devolver 204.");
    Check((await response.Content.ReadAsByteArrayAsync()).Length == 0, "204 no admite cuerpo.");
    Check(response.Headers.GetValues("Access-Control-Allow-Origin").Single() == TestHost.Origin, "Origen no permitido.");
    var methods = string.Join(",", response.Headers.GetValues("Access-Control-Allow-Methods"));
    Check(methods.Contains("PUT") && methods.Contains("DELETE") && !methods.Contains("PATCH"), "Métodos distintos.");
    var headers = string.Join(",", response.Headers.GetValues("Access-Control-Allow-Headers"));
    Check(headers.Contains("Authorization", StringComparison.OrdinalIgnoreCase)
        && headers.Contains("Content-Type", StringComparison.OrdinalIgnoreCase), "Headers distintos.");
    Check(!response.Headers.Contains("Access-Control-Allow-Credentials"), "No se usan cookies.");
});
foreach (var method in new[] { HttpMethod.Get, HttpMethod.Options })
    await Case($"origen ajeno {method}: 403 contractual", async () =>
    {
        using var request = new HttpRequestMessage(method, "/api/health");
        request.Headers.Add("Origin", "https://otro.example");
        if (method == HttpMethod.Options) request.Headers.Add("Access-Control-Request-Method", "GET");
        using var response = await healthy.Client.SendAsync(request);
        await Error(response, 403, "FORBIDDEN");
        Check(!response.Headers.Contains("Access-Control-Allow-Origin"), "No permitir origen ajeno.");
    });
foreach (var path in new[] { "/__verification/probe", "/api/no-existe" })
    await Case($"JSON mal formado antes del routing: {path}", async () =>
    {
        using var response = await healthy.Client.PostAsync(path,
            new StringContent("{\"name\":", Encoding.UTF8, "application/json"));
        var error = await Error(response, 400, "INVALID_JSON");
        Check(error.GetProperty("fields").EnumerateObject().Count() == 0, "JSON roto no expone detalles.");
    });
await Case("JSON escalar rechazado antes del binding", async () =>
{
    using var response = await healthy.Client.PostAsync("/__verification/probe",
        new StringContent("42", Encoding.UTF8, "application/json"));
    await Error(response, 400, "INVALID_JSON");
});
await Case("body supera 100kb: error JSON contractual", async () =>
{
    using var response = await healthy.Client.PostAsJsonAsync("/__verification/probe",
        new { name = new string('a', JsonBodyMiddleware.MaximumBodyBytes + 1) });
    await Error(response, 400, "INVALID_JSON");
});
await Case("campo desconocido no se ignora y no devuelve ProblemDetails", async () =>
{
    using var response = await healthy.Client.PostAsJsonAsync("/__verification/probe", new { name = "dato", extra = true });
    var error = await Error(response, 400, "VALIDATION_ERROR");
    Check(error.GetProperty("fields").TryGetProperty("extra", out _), "Falta campo extra.");
});
await Case("números como texto rechazados por binding estricto", async () =>
{
    using var response = await healthy.Client.PostAsJsonAsync("/__verification/probe", new { name = "dato", count = "2" });
    await Error(response, 400, "VALIDATION_ERROR");
});
await Case("body requerido ausente: error contractual", async () =>
{
    using var response = await healthy.Client.PostAsync("/__verification/probe", null);
    await Error(response, 400, "VALIDATION_ERROR");
});
await Case("body JSON vacío: error de validación", async () =>
{
    using var response = await healthy.Client.PostAsync("/__verification/probe",
        new StringContent("", Encoding.UTF8, "application/json"));
    await Error(response, 400, "VALIDATION_ERROR");
});
await Case("Content-Type incompatible: error de validación", async () =>
{
    using var response = await healthy.Client.PostAsync("/__verification/probe",
        new StringContent("""{"name":"dato"}""", Encoding.UTF8, "text/plain"));
    var error = await Error(response, 400, "VALIDATION_ERROR");
    Check(error.GetProperty("fields").TryGetProperty("body", out _), "Falta indicación sobre body.");
});
await Case("creación: 201 Location camelCase nulls y fechas UTC fffZ", async () =>
{
    using var response = await healthy.Client.PostAsJsonAsync("/__verification/probe", new { name = (string?)null });
    var body = await Json(response, 201);
    Check(response.Headers.Location?.OriginalString == "/__verification/probe/aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa",
        "Location distinto.");
    var data = body.GetProperty("data");
    Check(data.GetProperty("name").ValueKind == JsonValueKind.Null, "No omitir null.");
    Check(data.GetProperty("count").ValueKind == JsonValueKind.Null, "No omitir null numérico.");
    Check(data.GetProperty("id").GetString() == "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa", "GUID no contractual.");
    Check(data.GetProperty("createdAt").GetString() == "2026-12-04T18:34:56.123Z", "Fecha offset incorrecta.");
    Check(data.GetProperty("updatedAt").GetString() == "2026-12-04T18:34:56.123Z", "Fecha UTC incorrecta.");
});
await Case("borrado: 204 vacío mediante controlador base", async () =>
{
    using var response = await healthy.Client.DeleteAsync("/__verification/probe");
    Check(response.StatusCode == HttpStatusCode.NoContent, "Estado distinto de 204.");
    Check((await response.Content.ReadAsByteArrayAsync()).Length == 0, "204 contiene cuerpo.");
});
foreach (var (kind, status, code) in new[]
{
    ("auth",401,"AUTHENTICATION_REQUIRED"),("forbidden",403,"FORBIDDEN"),
    ("missing",404,"NOT_FOUND"),("conflict",409,"STATE_CONFLICT"),("invalid",400,"VALIDATION_ERROR")
})
    await Case($"resultado de servicio {kind} se traduce a {status}", async () =>
    {
        using var response = await healthy.Client.GetAsync("/__verification/probe/outcome/" + kind);
        await Error(response, status, code);
    });
foreach (var query in new[]
{
    "?extra=1","?page=1&page=2","?page=0","?page=01","?size=51","?size=0",
    "?page=9007199254740992","?page=9007199254740991&size=50"
})
    await Case($"query inválida {query}", async () =>
    {
        using var response = await healthy.Client.GetAsync("/__verification/probe/page" + query);
        await Error(response, 400, "INVALID_QUERY");
    });
foreach (var query in new[] { "", "?page=2&size=50", "?page=9007199254740991&size=1" })
    await Case($"paginación válida y lista vacía {query}", async () =>
    {
        using var response = await healthy.Client.GetAsync("/__verification/probe/page" + query);
        var body = await Json(response, 200);
        Check(body.GetProperty("data").ValueKind == JsonValueKind.Array, "data debe ser array.");
        var pagination = body.GetProperty("pagination");
        Check(pagination.GetProperty("total").GetInt64() == 0, "Total incorrecto.");
        Check(pagination.GetProperty("totalPages").GetInt64() == 0, "TotalPages incorrecto.");
    });
await Case("dependencia que lanza excepción produce 500 sin detalles", async () =>
{
    await using var failing = await TestHost.StartAsync(failing: true);
    using var request = new HttpRequestMessage(HttpMethod.Get, "/api/health");
    request.Headers.Add("Accept", "text/html");
    request.Headers.Add("Origin", TestHost.Origin);
    using var response = await failing.Client.SendAsync(request);
    var error = await Error(response, 500, "INTERNAL_ERROR");
    Check(error.GetProperty("message").GetString() == "No fue posible completar la operación.", "Mensaje distinto.");
});
foreach (var origin in new[] { "*", "https://ejemplo.test/ruta", "https://usuario@ejemplo.test", "file:///tmp" })
    await Case($"configuración de origen inválida {origin}", () =>
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
            { ["Client:Origin"] = origin }).Build();
        try { ClientOrigin.FromConfiguration(configuration); }
        catch (InvalidOperationException) { return Task.CompletedTask; }
        throw new InvalidOperationException("Debió rechazarse origen inválido.");
    });

Console.WriteLine($"OK EF03: {passed} comprobaciones HTTP/configuración; sin SQL, mocks de persistencia ni rutas de prueba en producción.");

internal sealed class FailingHealthService : IHealthService
{
    public ServiceResult<HealthDto> GetStatus() =>
        throw new InvalidOperationException("SQL_SENTINEL: detalle interno sintético que nunca debe salir al cliente.");
}

internal sealed class TestHost(WebApplication app, HttpClient client) : IAsyncDisposable
{
    internal const string Origin = "http://127.0.0.1:5173";
    internal HttpClient Client { get; } = client;

    internal static async Task<TestHost> StartAsync(bool failing = false)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Testing",
            ApplicationName = typeof(HealthController).Assembly.FullName,
            ContentRootPath = Path.GetTempPath(),
        });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string,string?> { ["Client:Origin"] = Origin });
        builder.Services.AddContractApi(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly);
        builder.Services.AddScoped<ProbeService>();
        if (failing)
        {
            builder.Services.RemoveAll<IHealthService>();
            builder.Services.AddSingleton<IHealthService, FailingHealthService>();
        }
        var app = builder.Build();
        app.UseContractApi();
        app.MapControllers();
        await app.StartAsync();
        var server = app.Services.GetRequiredService<IServer>();
        var address = server.Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        return new TestHost(app, new HttpClient { BaseAddress = new Uri(address), Timeout = TimeSpan.FromSeconds(10) });
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await app.StopAsync();
        await app.DisposeAsync();
    }
}
