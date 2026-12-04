using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

internal static class UiVerification
{
    internal static async Task RunAsync(string[] args)
    {
        const string demo = "InnovationHub_Final_Dev";
        if (!args.Contains("--confirm=" + demo)) throw new InvalidOperationException("Confirma solo Final_Dev para las cuentas efímeras identificadas.");
        var statePath = args.SingleOrDefault(a => a.StartsWith("--ui-state=", StringComparison.Ordinal))?[11..]
            ?? throw new InvalidOperationException("Falta --ui-state con el archivo privado de identificación de la prueba.");
        using var state = JsonDocument.Parse(await File.ReadAllTextAsync(statePath));
        var email = state.RootElement.GetProperty("email").GetString()
            ?? throw new InvalidOperationException("Falta el correo sintético.");
        var id = state.RootElement.GetProperty("id").GetGuid();
        if (!email.StartsWith("ef05.ui.", StringComparison.Ordinal) || !email.EndsWith("@example.test", StringComparison.Ordinal))
            throw new InvalidOperationException("La identificación debe corresponder al escenario sintético EF05.");
        string[] emails = [email, email.Replace("@", ".registro@", StringComparison.Ordinal)];
        var config = new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var connection = new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if (connection.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test"
            or demo or "InnovationHub_Final_Baseline" or "InnovationHub_Final_Test"))
            throw new InvalidOperationException("Conexión privada ajena a los destinos exclusivos.");
        connection.InitialCatalog = demo;
        var options = new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection.ConnectionString).Options;
        await using var db = new InnovationHubContext(options);
        if (db.Database.GetDbConnection().Database != demo) throw new InvalidOperationException("Destino UI incorrecto.");
        var users = await db.Users.AsNoTracking().Where(u => emails.Contains(u.EmailNormalized)).ToListAsync();
        if (users.Count != 2 || !users.Any(u => u.Id == id && u.EmailNormalized == email && u.FirstName == "Verificación")
            || !users.Any(u => u.EmailNormalized == emails[1] && u.FirstName == "Registro")
            || users.Any(u => u.LastName != "EF05" || u.PasswordHash is null || !u.Active))
            throw new InvalidOperationException("Las cuentas UI no coinciden con las dos identidades efímeras esperadas; no borrar.");
        Console.WriteLine("PASS UI: dos cuentas sintéticas persistidas con hash y datos esperados.");
        var ids = users.Select(u => u.Id).ToArray();
        var sessions = await db.Sessions.AsNoTracking().Where(s => ids.Contains(s.UserId)).ToListAsync();
        if (sessions.Count != 3 || sessions.Any(s => s.RevokedAt is null || s.TokenHash.Length != 64)
            || sessions.Count(s => s.UserId == id) != 2)
            throw new InvalidOperationException("Las sesiones UI no reflejan preparación, ingreso, registro y cierres esperados; no borrar.");
        Console.WriteLine("PASS UI: tres sesiones en SQL, todas revocadas por los cierres; solo hashes de tokens.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var removedSessions = await db.Sessions.Where(s => ids.Contains(s.UserId)).ExecuteDeleteAsync();
        var removedUsers = await db.Users.Where(u => ids.Contains(u.Id) && emails.Contains(u.EmailNormalized)).ExecuteDeleteAsync();
        if (removedSessions != 3 || removedUsers != 2) throw new InvalidOperationException("Limpieza inconsistente; transacción revertida.");
        await transaction.CommitAsync();
        if (await db.Users.AnyAsync(u => ids.Contains(u.Id)) || await db.Sessions.AnyAsync(s => ids.Contains(s.UserId)))
            throw new InvalidOperationException("Persisten datos sintéticos tras la limpieza.");
        Console.WriteLine("OK EF05 UI: cuentas y sesiones efímeras verificadas y eliminadas; sin borrar cuentas demo.");
    }
}
