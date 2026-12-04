using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface ISessionService
{
    Task<ServiceResult<SessionActor>> AuthenticateAsync(string? authorization, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> RevokeAsync(Guid sessionId, CancellationToken cancellationToken);
}

public sealed class SessionService(InnovationHubContext context, SessionTokenProtector tokens, TimeProvider clock) : ISessionService
{
    public async Task<ServiceResult<SessionActor>> AuthenticateAsync(string? authorization, CancellationToken cancellationToken)
    {
        // Misma sintaxis estricta que Express: Bearer exacto y base64url sin espacios.
        if (authorization is null || !authorization.StartsWith("Bearer ", StringComparison.Ordinal)) return Required();
        var token = authorization[7..];
        if (token.Length is < 20 or > 512 || token.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            return Required();
        var hash = tokens.Hash(token);
        var session = await context.Sessions.AsNoTracking().Where(s => s.TokenHash == hash)
            .Select(s => new { s.Id, s.UserId, s.RevokedAt, s.ExpiresAt, s.User.Active })
            .SingleOrDefaultAsync(cancellationToken);
        if (session is null || session.RevokedAt is not null) return Required();
        if (session.ExpiresAt <= clock.GetUtcNow())
            return ServiceResult<SessionActor>.Failure(new(ServiceErrorKind.Authentication,
                "SESSION_EXPIRED", "La sesión expiró. Inicia sesión nuevamente."));
        if (!session.Active) return Required();
        return ServiceResult<SessionActor>.Success(new(session.UserId, session.Id));
    }

    public async Task<ServiceResult<bool>> RevokeAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var now = UtcNow(clock);
        var changed = await context.Sessions.Where(s => s.Id == sessionId && s.RevokedAt == null && s.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), cancellationToken);
        return changed == 1 ? ServiceResult<bool>.Success(true)
            : ServiceResult<bool>.Failure(RequiredError());
    }

    internal static ServiceError RequiredError() => new(ServiceErrorKind.Authentication,
        "AUTHENTICATION_REQUIRED", "Se requiere una sesión válida.");
    private static ServiceResult<SessionActor> Required() => ServiceResult<SessionActor>.Failure(RequiredError());
    internal static DateTimeOffset UtcNow(TimeProvider clock)
    {
        var now = clock.GetUtcNow().ToUniversalTime();
        return new(now.Ticks - now.Ticks % TimeSpan.TicksPerMillisecond, TimeSpan.Zero);
    }
    internal static Session NewSession(Guid userId, string token, SessionTokenProtector tokens, DateTimeOffset now) => new()
    {
        Id = Guid.NewGuid(), UserId = userId, TokenHash = tokens.Hash(token),
        CreatedAt = now, ExpiresAt = now.AddMinutes(480), RevokedAt = null
    };
}
