using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Verificacion;

internal static class FinalDataVerification
{
    internal static async Task RunAsync(InnovationHubContext context, IConfiguration configuration, string operation)
    {
        var name = context.Database.GetDbConnection().Database;
        FinalDatabaseTarget.Require(name);
        if (operation == "check")
        {
            Console.WriteLine($"FINAL_TARGET {name}; conexión sin abrir.");
            return;
        }
        if (operation == "absent")
        {
            CoreVerification.Require(!await ExistsAsync(context), "Base final ausente.");
            Console.WriteLine($"ABSENT {name}");
            return;
        }
        if (operation == "migrate")
        {
            // Una base preexistente debe pertenecer al modelo conocido antes de modificarla.
            if (await ExistsAsync(context)) await RequireKnownDatabaseAsync(context, allowPending: true);
            await context.Database.MigrateAsync();
            await RequireKnownDatabaseAsync(context);
            var indexed=await InitiativeSearchBackfill.RunAsync(context);
            Console.WriteLine($"MIGRATED {name}; cinco migraciones aplicadas; índices normalizados rellenados: {indexed}.");
            return;
        }
        if (operation == "reset-test")
        {
            if (name != FinalDatabaseTarget.Test || configuration["confirm"] != FinalDatabaseTarget.Test)
                throw new InvalidOperationException("El borrado exige Final_Test y --confirm=InnovationHub_Final_Test.");
            if (await ExistsAsync(context))
            {
                await RequireKnownDatabaseAsync(context, allowPending: true);
                await context.Database.EnsureDeletedAsync();
            }
            Console.WriteLine($"RESET {name}; solo base desechable.");
            return;
        }
        if (operation is not ("baseline" or "fingerprint" or "demo" or "verify-demo"))
            throw new InvalidOperationException("Operación final desconocida; no se ejecutó ninguna escritura.");
        await RequireKnownDatabaseAsync(context, allowPending: operation == "fingerprint");
        if (operation == "baseline")
        {
            if (name is not (FinalDatabaseTarget.Baseline or FinalDatabaseTarget.Test))
                throw new InvalidOperationException("Las comprobaciones estáticas rechazan la base demo.");
            CoreVerification.Require(!await context.Users.AnyAsync(u => u.PasswordHash != null),
                "Baseline sin credenciales de demostración.");
            await DomainVerification.RunAsync(context);
        }
        else if (operation == "demo")
        {
            var initializer = new DemoAccountInitializer(context, new ScryptPasswordHasher());
            var count = await initializer.InitializeAsync(configuration["Demo:Password"]);
            Console.WriteLine($"DEMO {name}; credenciales inicializadas: {count}; las existentes se conservan.");
        }
        else if (operation == "verify-demo")
        {
            if (name is not (FinalDatabaseTarget.Demo or FinalDatabaseTarget.Test))
                throw new InvalidOperationException("Verificación demo solo en Final_Dev o Final_Test.");
            var password = configuration["Demo:Password"]
                ?? throw new InvalidOperationException("Falta Demo:Password en User Secrets.");
            var users = await context.Users.AsNoTracking().Where(u => DemoAccountInitializer.UserIds.Contains(u.Id)).ToListAsync();
            var hasher = new ScryptPasswordHasher();
            CoreVerification.Require(users.Count == 5 && users.Count(u => u.Active) == 4,
                "Cinco cuentas demo: cuatro activas y una inactiva.");
            CoreVerification.Require(users.All(u => hasher.Verify(password, u.PasswordHash)
                && !hasher.Verify(password + "!incorrecta", u.PasswordHash)), "Cinco hashes verificables; clave incorrecta rechazada.");
            CoreVerification.Require(users.Select(u => u.PasswordHash).Distinct().Count() == 5,
                "Sal aleatoria independiente para cada cuenta.");
            Console.WriteLine($"VERIFIED_DEMO {name}; sin imprimir credenciales ni hashes.");
        }
        else
        {
            await context.Database.OpenConnectionAsync();
            try
            {
                var hash = await MigrationComparison.FingerprintDatabaseAsync((SqlConnection)context.Database.GetDbConnection());
                Console.WriteLine($"SNAPSHOT {name} {hash}");
            }
            finally { await context.Database.CloseConnectionAsync(); }
        }
    }

    private static async Task<bool> ExistsAsync(InnovationHubContext context)
    {
        var builder = new SqlConnectionStringBuilder(context.Database.GetDbConnection().ConnectionString)
            { InitialCatalog = "master" };
        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT DB_ID(@name)", connection);
        command.Parameters.AddWithValue("@name", context.Database.GetDbConnection().Database);
        return await command.ExecuteScalarAsync() is not DBNull;
    }

    private static async Task RequireKnownDatabaseAsync(InnovationHubContext context, bool allowPending=false)
    {
        var expected = context.Database.GetMigrations().ToArray();
        var applied = (await context.Database.GetAppliedMigrationsAsync()).ToArray();
        CoreVerification.Require(expected.Length == 5
            && (applied.Length == 5 || (allowPending && applied.Length is 2 or 3 or 4))
            && expected.Take(applied.Length).SequenceEqual(applied),
            "Historial final conocido: cinco migraciones, o un prefijo conocido de dos/tres/cuatro antes de migrar.");
        await context.Database.OpenConnectionAsync();
        try
        {
            await using var command = new SqlCommand("""
                SELECT COUNT(*) FROM sys.objects o JOIN sys.schemas s ON s.schema_id=o.schema_id
                WHERE o.is_ms_shipped=0 AND
                  ((o.type='U' AND (s.name<>'dbo' OR o.name NOT IN
                    ('Users','Sessions','Categories','Skills','UserSkills','UserInterests',
                     'Initiatives','InitiativeSkills','InitiativeTags','ParticipationRequests',
                     'Memberships','MembershipEvents','Projects','ProjectTechnologies','__EFMigrationsHistory')))
                   OR o.type IN ('V','P','PC','FN','IF','TF','FS','FT','TR','TA','SN','SO'))
                """, (SqlConnection)context.Database.GetDbConnection());
            CoreVerification.Require(Convert.ToInt32(await command.ExecuteScalarAsync()) == 0,
                "Sin objetos de aplicación ajenos al modelo recibido.");
        }
        finally { await context.Database.CloseConnectionAsync(); }
    }
}
