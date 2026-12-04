using System.Data;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Datos;

internal sealed class DemoAccountInitializer(InnovationHubContext context, IPasswordHasher hasher)
{
    internal static readonly Guid[] UserIds =
    [
        Guid.Parse("11111111-1111-4111-8111-111111111111"),
        Guid.Parse("22222222-2222-4222-8222-222222222222"),
        Guid.Parse("33333333-3333-4333-8333-333333333333"),
        Guid.Parse("44444444-4444-4444-8444-444444444444"),
        Guid.Parse("55555555-5555-4555-8555-555555555555")
    ];

    internal async Task<int> InitializeAsync(string? password, CancellationToken cancellationToken = default)
    {
        if (context.Database.GetDbConnection().Database is not (FinalDatabaseTarget.Demo or FinalDatabaseTarget.Test))
            throw new InvalidOperationException("Las credenciales demo solo se inicializan en Final_Dev o Final_Test.");
        if (password is null || password.Length is < 10 or > 128
            || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw new InvalidOperationException("Configura Demo:Password en User Secrets (10–128 caracteres, letra y número).");

        // Serializar inicializadores concurrentes; nunca sobrescribir una clave ya definida.
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var users = await context.Users.Where(u => UserIds.Contains(u.Id)).OrderBy(u => u.Id).ToListAsync(cancellationToken);
        if (users.Count != UserIds.Length)
            throw new InvalidOperationException("Faltan cuentas sintéticas del seed; no se inicializó ninguna.");
        var changed = 0;
        foreach (var user in users.Where(u => u.PasswordHash is null))
        {
            user.PasswordHash = hasher.Hash(password);
            user.UpdatedAt = DateTimeOffset.UtcNow;
            changed++;
        }
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return changed;
    }
}
