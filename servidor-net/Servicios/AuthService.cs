using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface IAuthService
{
    Task<ServiceResult<AuthSessionDto>> RegisterAsync(RegisterDto input, CancellationToken cancellationToken);
    Task<ServiceResult<AuthSessionDto>> LoginAsync(LoginDto input, CancellationToken cancellationToken);
    Task<ServiceResult<OwnUserDto>> MeAsync(Guid userId, CancellationToken cancellationToken);
    Task<ServiceResult<bool>> LogoutAsync(Guid sessionId, JsonElement? body, CancellationToken cancellationToken);
}

public sealed class AuthService(InnovationHubContext context, IPasswordHasher passwords,
    PasswordComparison comparison, SessionTokenProtector tokens, ISessionService sessions, TimeProvider clock) : IAuthService
{
    public async Task<ServiceResult<AuthSessionDto>> RegisterAsync(RegisterDto input, CancellationToken cancellationToken)
    {
        if (AuthValidation.Register(input) is { } error) return ServiceResult<AuthSessionDto>.Failure(error);
        var now = SessionService.UtcNow(clock);
        var user = new User
        {
            Id = Guid.NewGuid(), FirstName = input.FirstName!.Trim(), LastName = input.LastName!.Trim(),
            MemberType = input.MemberType!, Email = input.Email!.Trim(), EmailNormalized = AuthValidation.NormalizeEmail(input.Email),
            PasswordHash = passwords.Hash(input.Password!), Availability = "medium", Active = true,
            CreatedAt = now, UpdatedAt = now
        };
        var token = tokens.Create();
        var session = SessionService.NewSession(user.Id, token, tokens, now);
        context.Users.Add(user);
        context.Sessions.Add(session);
        try
        {
            // Una sola unidad de trabajo: EF envuelve ambos INSERT en una transacción.
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (DuplicateEmail(exception))
        {
            context.ChangeTracker.Clear();
            return ServiceResult<AuthSessionDto>.Failure(new(ServiceErrorKind.Conflict,
                "EMAIL_ALREADY_EXISTS", "Ya existe una cuenta con ese correo electrónico.",
                new Dictionary<string,string> { ["email"] = "Ya está registrado." }));
        }
        return ServiceResult<AuthSessionDto>.Success(Response(user, token, session.ExpiresAt));
    }

    public async Task<ServiceResult<AuthSessionDto>> LoginAsync(LoginDto input, CancellationToken cancellationToken)
    {
        if (AuthValidation.Login(input) is { } error) return ServiceResult<AuthSessionDto>.Failure(error);
        var email = AuthValidation.NormalizeEmail(input.Email!);
        var user = await context.Users.AsNoTracking().SingleOrDefaultAsync(u => u.EmailNormalized == email, cancellationToken);
        var matches = passwords.Verify(input.Password!, user?.PasswordHash ?? comparison.DummyHash);
        if (user is null || !matches || !user.Active)
            return ServiceResult<AuthSessionDto>.Failure(new(ServiceErrorKind.Authentication,
                "INVALID_CREDENTIALS", "El correo o la contraseña no son válidos."));
        var token = tokens.Create();
        var session = SessionService.NewSession(user.Id, token, tokens, SessionService.UtcNow(clock));
        context.Sessions.Add(session);
        await context.SaveChangesAsync(cancellationToken);
        return ServiceResult<AuthSessionDto>.Success(Response(user, token, session.ExpiresAt));
    }

    public async Task<ServiceResult<OwnUserDto>> MeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking().AsSingleQuery().Where(u => u.Id == userId && u.Active)
            .Select(UserProjection.Own).SingleOrDefaultAsync(cancellationToken);
        return user is null ? ServiceResult<OwnUserDto>.Failure(SessionService.RequiredError())
            : ServiceResult<OwnUserDto>.Success(user);
    }

    public Task<ServiceResult<bool>> LogoutAsync(Guid sessionId, JsonElement? body, CancellationToken cancellationToken)
    {
        var hasFields = body is { ValueKind: JsonValueKind.Object } element ? element.EnumerateObject().Any()
            : body is { ValueKind: JsonValueKind.Array } array && array.GetArrayLength() > 0;
        if (hasFields)
            return Task.FromResult(ServiceResult<bool>.Failure(new(ServiceErrorKind.Validation,
                "VALIDATION_ERROR", "Esta operación no acepta cuerpo.",
                new Dictionary<string,string> { ["body"] = "Debe omitirse." })));
        return sessions.RevokeAsync(sessionId, cancellationToken);
    }

    private static AuthSessionDto Response(User user, string token, DateTimeOffset expiresAt) => new(
        new(user.Id, user.FirstName, user.LastName, user.MemberType, user.Email), token, expiresAt);

    private static bool DuplicateEmail(DbUpdateException exception) => exception.InnerException is SqlException sql
        && sql.Errors.Cast<SqlError>().Any(e => e.Number is 2601 or 2627
            && e.Message.Contains("UX_Users_EmailNormalized", StringComparison.Ordinal));
}
