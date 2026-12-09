using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public sealed partial class RequestsService
{
    private async Task<ServiceResult<T>> TransactAsync<T>(
        Func<Task<ServiceResult<T>>> operation,
        CancellationToken ct)
    {
        try
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            var result = await operation();

            if (!result.IsSuccess)
                return result;

            await transaction.CommitAsync(ct);

            return result;
        }
        catch (DbUpdateConcurrencyException)
        {
            context.ChangeTracker.Clear();

            return Fail<T>(ConcurrentModification());
        }
        catch (DbUpdateException error)
            when (error.InnerException is SqlException
            {
                Number: 1205
            })
        {
            context.ChangeTracker.Clear();

            return Fail<T>(ConcurrentModification());
        }
        catch (SqlException error)
            when (error.Number == 1205)
        {
            context.ChangeTracker.Clear();

            return Fail<T>(ConcurrentModification());
        }
        catch (DbUpdateException error)
            when (error.InnerException is SqlException sql &&
                  sql.Number is 2601 or 2627)
        {
            context.ChangeTracker.Clear();

            if (sql.Message.Contains(
                    "UX_Requests_Pending",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Fail<T>(
                    DuplicatePending(
                        "Ya tienes una solicitud pendiente en esta iniciativa."
                    )
                );
            }

            if (sql.Message.Contains(
                    "UX_Memberships_Active",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Fail<T>(
                    ActiveMember(
                        "Ya formas parte de este equipo."
                    )
                );
            }

            throw;
        }
    }

    private async Task<DateTimeOffset> TouchInitiativeAsync(
        Initiative initiative,
        CancellationToken ct)
    {
        var now = SessionService.UtcNow(clock);

        initiative.Revision = checked(initiative.Revision + 1);
        initiative.UpdatedAt = now;

        // La revisión original forma parte del WHERE
        // debido al token de concurrencia configurado en EF.
        await context.SaveChangesAsync(ct);

        return now;
    }

    private Task<bool> HasActiveMembershipAsync(
        Guid initiativeId,
        Guid userId,
        CancellationToken ct)
        => context.Memberships.AnyAsync(
            member =>
                member.InitiativeId == initiativeId &&
                member.UserId == userId &&
                member.State == "active",
            ct
        );

    private Task<bool> HasPendingRequestAsync(
        Guid initiativeId,
        Guid userId,
        CancellationToken ct)
        => context.ParticipationRequests.AnyAsync(
            request =>
                request.InitiativeId == initiativeId &&
                request.ApplicantId == userId &&
                request.State == "pending",
            ct
        );

    private Task<bool> HasOwnActiveSkillAsync(
        Guid userId,
        Guid skillId,
        CancellationToken ct)
        => context.UserSkills.AnyAsync(
            entry =>
                entry.UserId == userId &&
                entry.SkillId == skillId &&
                entry.User.Active &&
                entry.Skill.Active,
            ct
        );

    private Task<ParticipationRequestDto> ProjectRequestAsync(
        Guid id,
        CancellationToken ct)
        => context.ParticipationRequests
            .AsNoTracking()
            .Where(request => request.Id == id)
            .Select(Projection)
            .SingleAsync(ct);

    private sealed record RequestIdentity(
        Guid InitiativeId,
        Guid ApplicantId
    );

    private Task<RequestIdentity?> GetIdentityAsync(
        Guid id,
        CancellationToken ct)
        => context.ParticipationRequests
            .AsNoTracking()
            .Where(request => request.Id == id)
            .Select(request => new RequestIdentity(
                request.InitiativeId,
                request.ApplicantId
            ))
            .SingleOrDefaultAsync(ct);

    private static bool IsRequestable(string state)
        => state is "published" or "forming_team" or "converted";

    private static ServiceError ConcurrentModification()
        => new(
            ServiceErrorKind.Conflict,
            "CONCURRENT_MODIFICATION",
            "El recurso cambió durante la operación; actualiza e intenta nuevamente."
        );

    private static ServiceError DuplicatePending(string message)
        => new(
            ServiceErrorKind.Conflict,
            "PENDING_REQUEST_EXISTS",
            message
        );

    private static ServiceError ActiveMember(string message)
        => new(
            ServiceErrorKind.Conflict,
            "ACTIVE_MEMBER_EXISTS",
            message
        );
}
