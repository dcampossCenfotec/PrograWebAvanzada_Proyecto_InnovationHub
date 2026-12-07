using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface IInitiativeRemovalService
{
    Task<ServiceResult<InitiativeArchiveDto>> ArchiveAsync(string id,Guid actorId,IReadOnlyDictionary<string,string[]> query,bool hasBody,CancellationToken cancellationToken);
    Task<ServiceResult<bool>> DeleteAsync(string id,Guid actorId,IReadOnlyDictionary<string,string[]> query,bool hasBody,CancellationToken cancellationToken);
}

public sealed class InitiativeRemovalService(InnovationHubContext context,TimeProvider clock):IInitiativeRemovalService
{
    public async Task<ServiceResult<InitiativeArchiveDto>> ArchiveAsync(string id,Guid actorId,IReadOnlyDictionary<string,string[]> query,bool hasBody,CancellationToken cancellationToken)
    {
        var result=await ExecuteAsync(id,actorId,query,hasBody,true,cancellationToken);
        return result.Error is {} error?ServiceResult<InitiativeArchiveDto>.Failure(error)
            :ServiceResult<InitiativeArchiveDto>.Success(new(Guid.Parse(id),"archived","archived"));
    }
    public Task<ServiceResult<bool>> DeleteAsync(string id,Guid actorId,IReadOnlyDictionary<string,string[]> query,bool hasBody,CancellationToken cancellationToken)
        =>ExecuteAsync(id,actorId,query,hasBody,false,cancellationToken);

    private async Task<ServiceResult<bool>> ExecuteAsync(string id,Guid actorId,IReadOnlyDictionary<string,string[]> query,bool hasBody,bool archive,CancellationToken ct)
    {
        if(!ContractId.TryParse(id,out var key))return Failure(new(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",new Dictionary<string,string>{["id"]="Debe ser un UUID válido."}));
        var fields=query.Keys.ToDictionary(name=>name,_=>"Este campo no está permitido.",StringComparer.Ordinal);
        if(fields.Count>0)return Failure(new(ServiceErrorKind.InvalidQuery,"INVALID_QUERY","Revisa los parámetros de consulta.",fields));
        if(hasBody)return Failure(new(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",new Dictionary<string,string>{["body"]="Esta operación no recibe cuerpo JSON."}));
        try{return await TransactAsync(key,actorId,archive,ct);}
        catch(DbUpdateConcurrencyException){return await AfterConflictAsync(key,archive,ct);}
        catch(DbUpdateException exception) when(exception.InnerException is SqlException {Number:1205}){return await AfterConflictAsync(key,archive,ct);}
        catch(SqlException exception) when(exception.Number==1205){return await AfterConflictAsync(key,archive,ct);}
    }

    private async Task<ServiceResult<bool>> TransactAsync(Guid id,Guid actorId,bool archive,CancellationToken ct)
    {
        await using var transaction=await context.Database.BeginTransactionAsync(ct);
        var initiative=await context.Initiatives.SingleOrDefaultAsync(i=>i.Id==id,ct);
        if(initiative is null)return Failure(new(ServiceErrorKind.NotFound,"NOT_FOUND","No se encontró el recurso solicitado."));
        if(initiative.OwnerId!=actorId)return Failure(new(ServiceErrorKind.Forbidden,"FORBIDDEN","No tienes permiso para realizar esta acción."));
        if(archive&&initiative.State=="archived")return ServiceResult<bool>.Success(true);
        // La misma fila/revisión coordina edición y futuras transiciones de relaciones.
        // El bloqueo de escritura dura hasta commit/rollback; inspeccionar después.
        initiative.Revision=checked(initiative.Revision+1);
        initiative.UpdatedAt=SessionService.UtcNow(clock);
        if(archive)initiative.State="archived";
        await context.SaveChangesAsync(ct);
        if(!archive)
        {
            var history=await InspectAsync(initiative,ct);
            if(history is null)return History(); // Dispose revierte incluso fecha/revisión.
            if(await context.MembershipEvents.Where(e=>e.Id==history.EventId).ExecuteDeleteAsync(ct)!=1
                ||await context.Memberships.Where(m=>m.Id==history.MembershipId).ExecuteDeleteAsync(ct)!=1)
                throw new DbUpdateConcurrencyException("No se confirmó el agregado inicial.");
            // FK restrictivas: evento → periodo → iniciativa; skills/tags tienen cascade.
            context.Initiatives.Remove(initiative);
            await context.SaveChangesAsync(ct);
        }
        await transaction.CommitAsync(ct);return ServiceResult<bool>.Success(true);
    }

    private async Task<InitialHistory?> InspectAsync(Initiative initiative,CancellationToken ct)
    {
        if(initiative.State=="converted"
            ||await context.ParticipationRequests.AnyAsync(r=>r.InitiativeId==initiative.Id,ct)
            ||await context.Projects.AnyAsync(p=>p.SourceInitiativeId==initiative.Id,ct))return null;
        var periods=await context.Memberships.AsNoTracking().Where(m=>m.InitiativeId==initiative.Id).Take(2).ToArrayAsync(ct);
        if(periods.Length!=1)return null;
        var period=periods[0];
        if(period.UserId!=initiative.OwnerId||period.State!="active"||period.SourceRequestId is not null)return null;
        var events=await context.MembershipEvents.AsNoTracking().Where(e=>e.Membership.InitiativeId==initiative.Id).Take(2).ToArrayAsync(ct);
        if(events.Length!=1)return null;
        var joined=events[0];
        if(joined.MembershipId!=period.Id||joined.ActorId!=initiative.OwnerId||joined.Type!="joined"
            ||joined.RequestId is not null||joined.OccurredAt!=period.JoinedAt)return null;
        return new(period.Id,joined.Id);
    }
    private async Task<ServiceResult<bool>> AfterConflictAsync(Guid id,bool archive,CancellationToken ct)
    {
        // TransactAsync ya dispuso/retrocedió su transacción antes de entrar aquí.
        context.ChangeTracker.Clear();
        if(!archive)
        {
            var current=await context.Initiatives.AsNoTracking().SingleOrDefaultAsync(i=>i.Id==id,ct);
            if(current is not null&&await InspectAsync(current,ct) is null)return History();
        }
        return Failure(new(ServiceErrorKind.Conflict,"CONCURRENT_MODIFICATION","La iniciativa cambió durante la operación. Actualiza e intenta nuevamente."));
    }
    private static ServiceResult<bool> History()=>Failure(new(ServiceErrorKind.Conflict,"INITIATIVE_HAS_HISTORY","No se puede eliminar una iniciativa con historial. Puedes archivarla para conservar sus relaciones."));
    private static ServiceResult<bool> Failure(ServiceError error)=>ServiceResult<bool>.Failure(error);
    private sealed record InitialHistory(Guid MembershipId,Guid EventId);
}
