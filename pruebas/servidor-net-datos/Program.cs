using System.Text.Json;
using InnovationHub.ServidorNet.Servicios;

// Protocolo privado por stdin para interoperabilidad; nunca usa credenciales demo.
var request = JsonSerializer.Deserialize<PasswordProbe>(await Console.In.ReadToEndAsync())
    ?? throw new InvalidOperationException("Falta caso de prueba.");
var hasher = new ScryptPasswordHasher();
if (request.Operation == "hash") Console.Write(JsonSerializer.Serialize(hasher.Hash(request.Password)));
else if (request.Operation == "verify") Console.Write(JsonSerializer.Serialize(hasher.Verify(request.Password, request.Encoded)));
else throw new InvalidOperationException("Operación de prueba inválida.");

internal sealed record PasswordProbe(string Operation, string Password, string? Encoded);
