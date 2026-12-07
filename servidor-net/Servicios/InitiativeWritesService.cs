using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Servicios;

public interface IInitiativeWritesService
{
    Task<ServiceResult<InitiativeDto>> CreateAsync(Guid actorId,CreateInitiativeDto input,CancellationToken cancellationToken);
    Task<ServiceResult<InitiativeDto>> UpdateAsync(string id,Guid actorId,UpdateInitiativeDto input,CancellationToken cancellationToken);
}

public sealed class InitiativeWritesService(InnovationHubContext context,IInitiativeQueriesService queries,TimeProvider clock):IInitiativeWritesService
{
    public async Task<ServiceResult<InitiativeDto>> CreateAsync(Guid actorId,CreateInitiativeDto input,CancellationToken cancellationToken)
    {
        var validation=InitiativeWriteValidation.Read(input);
        if(validation.Error is {} error)return ServiceResult<InitiativeDto>.Failure(error);
        var value=validation.Value!;
        await using var transaction=await context.Database.BeginTransactionAsync(cancellationToken);
        if(await CatalogError(value,cancellationToken) is {} catalogs)return ServiceResult<InitiativeDto>.Failure(catalogs);
        var now=SessionService.UtcNow(clock);
        var initiative=new Initiative {Id=Guid.NewGuid(),OwnerId=actorId,Title=value.Title,Type=value.Type,Summary=value.Summary,
            Description=value.Description,Problem=value.Problem,Beneficiaries=value.Beneficiaries,CategoryId=value.CategoryId,
            EstimatedMembers=value.EstimatedMembers,Visibility=value.Visibility,State="published",Revision=0,CreatedAt=now,UpdatedAt=now};
        SetLists(initiative,value);InitiativeSearch.Apply(initiative,value.Tags);
        var membership=new Membership {Id=Guid.NewGuid(),InitiativeId=initiative.Id,UserId=actorId,Role="Propietario",State="active",JoinedAt=now};
        context.Initiatives.Add(initiative);context.Memberships.Add(membership);
        context.MembershipEvents.Add(new MembershipEvent {Id=Guid.NewGuid(),MembershipId=membership.Id,ActorId=actorId,Type="joined",OccurredAt=now});
        await context.SaveChangesAsync(cancellationToken);
        var response=await queries.GetAsync(initiative.Id.ToString(),new Dictionary<string,string[]>(),actorId,cancellationToken);
        if(!response.IsSuccess)return response; // Dispose revierte; no confirmar sin representación del agregado.
        await transaction.CommitAsync(cancellationToken);return response;
    }

    public async Task<ServiceResult<InitiativeDto>> UpdateAsync(string id,Guid actorId,UpdateInitiativeDto input,CancellationToken cancellationToken)
    {
        if(!ContractId.TryParse(id,out var key))return Fail(ServiceErrorKind.Validation,"VALIDATION_ERROR","Revisa los campos indicados.",new Dictionary<string,string>{["id"]="Debe ser un UUID válido."});
        var validation=InitiativeWriteValidation.Read(input);
        if(validation.Error is {} error)return ServiceResult<InitiativeDto>.Failure(error);
        var value=validation.Value!;
        await using var transaction=await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var initiative=await context.Initiatives.Include(i=>i.InitiativeSkills).Include(i=>i.Tags).AsSplitQuery()
                .SingleOrDefaultAsync(i=>i.Id==key,cancellationToken);
            if(initiative is null)return Fail(ServiceErrorKind.NotFound,"NOT_FOUND","No se encontró el recurso solicitado.");
            if(initiative.OwnerId!=actorId)return Fail(ServiceErrorKind.Forbidden,"FORBIDDEN","No tienes permiso para realizar esta acción.");
            if(initiative.State=="archived")return Fail(ServiceErrorKind.Conflict,"STATE_CONFLICT","La iniciativa archivada no puede modificarse.");
            if(await CatalogError(value,cancellationToken) is {} catalogs)return ServiceResult<InitiativeDto>.Failure(catalogs);
            var members=await context.Memberships.CountAsync(m=>m.InitiativeId==key&&m.State=="active",cancellationToken);
            if(value.EstimatedMembers<initiative.EstimatedMembers&&value.EstimatedMembers<members)
                return ServiceResult<InitiativeDto>.Failure(InitiativeWriteValidation.Error(new Dictionary<string,string>{["estimatedMembers"]="No puede reducirse por debajo de los miembros activos."}));
            initiative.Title=value.Title;initiative.Type=value.Type;initiative.Summary=value.Summary;initiative.Description=value.Description;
            initiative.Problem=value.Problem;initiative.Beneficiaries=value.Beneficiaries;initiative.CategoryId=value.CategoryId;
            initiative.EstimatedMembers=value.EstimatedMembers;initiative.Visibility=value.Visibility;
            initiative.UpdatedAt=SessionService.UtcNow(clock);initiative.Revision=checked(initiative.Revision+1);
            InitiativeSearch.Apply(initiative,value.Tags);
            // Escribir la revisión común antes de tocar relaciones: las otras transiciones
            // deben competir por la misma fila. EF incluye Revision original en WHERE.
            await context.SaveChangesAsync(cancellationToken);
            context.InitiativeSkills.RemoveRange(initiative.InitiativeSkills);context.InitiativeTags.RemoveRange(initiative.Tags);
            await context.SaveChangesAsync(cancellationToken);
            SetLists(initiative,value);
            await context.SaveChangesAsync(cancellationToken);
            var response=await queries.GetAsync(id,new Dictionary<string,string[]>(),actorId,cancellationToken);
            if(!response.IsSuccess)return response;
            await transaction.CommitAsync(cancellationToken);return response;
        }
        catch(DbUpdateConcurrencyException){return Concurrent();}
        catch(DbUpdateException exception) when(exception.InnerException is SqlException {Number:1205}){return Concurrent();}
        catch(SqlException exception) when(exception.Number==1205){return Concurrent();}
    }
    private async Task<ServiceError?> CatalogError(InitiativeWriteValues input,CancellationToken cancellationToken)
    {
        var fields=new Dictionary<string,string>();
        if(!await context.Categories.AnyAsync(c=>c.Id==input.CategoryId&&c.Active,cancellationToken))fields["categoryId"]="La categoría no existe o está inactiva.";
        if(await context.Skills.CountAsync(s=>s.Active&&input.SkillIds.Contains(s.Id),cancellationToken)!=input.SkillIds.Length)
            fields["skillIds"]="Una o más competencias no existen o están inactivas.";
        return fields.Count==0?null:InitiativeWriteValidation.Error(fields);
    }
    private void SetLists(Initiative initiative,InitiativeWriteValues input)
    {
        initiative.InitiativeSkills=input.SkillIds.Select((id,index)=>new InitiativeSkill {InitiativeId=initiative.Id,SkillId=id,Position=index}).ToList();
        initiative.Tags=input.Tags.Select((tag,index)=>new InitiativeTag {InitiativeId=initiative.Id,Position=index,Value=tag,NormalizedValue=InitiativeSearch.TagKey(tag)}).ToList();
        context.InitiativeSkills.AddRange(initiative.InitiativeSkills);context.InitiativeTags.AddRange(initiative.Tags);
    }
    private static ServiceResult<InitiativeDto> Concurrent()=>Fail(ServiceErrorKind.Conflict,"CONCURRENT_MODIFICATION","La iniciativa cambió durante la operación. Actualiza e intenta nuevamente.");
    private static ServiceResult<InitiativeDto> Fail(ServiceErrorKind kind,string code,string message,IReadOnlyDictionary<string,string>? fields=null)
        =>ServiceResult<InitiativeDto>.Failure(new(kind,code,message,fields));
}
