using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Modelos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Dos fixtures propios de React; no es una herramienta de limpieza general.
internal static class RemovalUiAudit
{
    private const string Database="InnovationHub_Final_Dev";
    private static readonly string StatePath=Path.Combine(Path.GetTempPath(),"innovation-hub-ef09-ui.json");
    private sealed record State(Guid Eligible,Guid History,Guid Request,Guid[] Members,Guid[] Events,string Original,DateTimeOffset Started,DateTimeOffset Created,string Prefix);
    internal static async Task RunAsync(string[] args)
    {
        if(!args.Contains("--confirm="+Database))throw new InvalidOperationException("Confirma solo Final_Dev.");
        var mode=args.Single(a=>a.StartsWith("--removal-ui="))[13..];
        if(mode is not ("prepare" or "verify" or "cleanup" or "cancel"))throw new InvalidOperationException("Modo no permitido.");
        var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var target=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if(target.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or Database or "InnovationHub_Final_Baseline" or "InnovationHub_Final_Test"))throw new InvalidOperationException("Catálogo privado desconocido.");
        target.InitialCatalog=Database;var connection=target.ConnectionString;
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        Check((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Cinco migraciones completas.");
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");
        if(mode=="prepare")
        {
            Check(!File.Exists(StatePath)&&await db.Sessions.CountAsync()==0,"Sin preparación previa ni sesiones ajenas.");
            var started=DateTimeOffset.UtcNow;var created=started.AddMinutes(-1);created=new(created.Ticks-created.Ticks%TimeSpan.TicksPerMillisecond,TimeSpan.Zero);
            var prefix="EF09 UI "+Guid.NewGuid().ToString("N")[..10];var eligible=Guid.NewGuid();var history=Guid.NewGuid();var request=Guid.NewGuid();
            var members=new[]{Guid.NewGuid(),Guid.NewGuid()};var events=new[]{Guid.NewGuid(),Guid.NewGuid()};
            var saved=new State(eligible,history,request,members,events,await UpgradeAudit.Fingerprint(connection),started,created,prefix);
            await using var tx=await db.Database.BeginTransactionAsync();
            foreach(var (id,index) in new[]{(eligible,0),(history,1)})
            {
                var initiative=new Initiative{Id=id,OwnerId=owner,Title=prefix+(index==0?" eliminable":" con historial"),Type="idea",Summary="Comprobar acciones independientes desde React y SQL.",Description="Fixture sintético para probar archivo y eliminación sin tocar iniciativas existentes.",Problem="Evitar borrar historial y verificar archivo independiente.",Beneficiaries="Comunidad de prueba",CategoryId="education",EstimatedMembers=4,Visibility="public",State="published",CreatedAt=created,UpdatedAt=created};
                InitiativeSearch.Apply(initiative,["ef09"]);db.Initiatives.Add(initiative);db.InitiativeSkills.Add(new(){InitiativeId=id,SkillId=Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2"),Position=0});
                db.InitiativeTags.Add(new(){InitiativeId=id,Position=0,Value="ef09",NormalizedValue=InitiativeSearch.TagKey("ef09")});
                db.Memberships.Add(new(){Id=members[index],InitiativeId=id,UserId=owner,Role="Propietario",State="active",JoinedAt=created});
                db.MembershipEvents.Add(new(){Id=events[index],MembershipId=members[index],ActorId=owner,Type="joined",OccurredAt=created});
            }
            db.ParticipationRequests.Add(new(){Id=request,InitiativeId=history,ApplicantId=Guid.Parse("33333333-3333-4333-8333-333333333333"),OfferedSkillId=Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2"),Message="Solicitud cancelada sintética para conservar historial.",Role="Colaborador",Availability="medium",State="cancelled",CreatedAt=created,UpdatedAt=created});
            await db.SaveChangesAsync();await File.WriteAllTextAsync(StatePath,JsonSerializer.Serialize(saved));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(StatePath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
            await tx.CommitAsync();
            Console.WriteLine("ELIGIBLE "+eligible+" "+prefix+" eliminable");Console.WriteLine("HISTORY "+history+" "+prefix+" con historial");return;
        }
        var state=JsonSerializer.Deserialize<State>(await File.ReadAllTextAsync(StatePath))??throw new InvalidOperationException("Falta estado propio.");
        if(mode=="cancel")
        {
            Check(await db.Sessions.CountAsync()==0,"Preparación nunca utilizada: cero sesiones.");
            var ownIds=new[]{state.Eligible,state.History};
            var entries=await db.Initiatives.AsNoTracking().Where(i=>ownIds.Contains(i.Id)).ToArrayAsync();
            Check(entries.Length==2&&entries.All(i=>i.OwnerId==owner&&i.State=="published"&&i.Revision==0&&i.CreatedAt==state.Created&&i.UpdatedAt==state.Created
                &&i.Title==state.Prefix+(i.Id==state.Eligible?" eliminable":" con historial")),"Dos fixtures sin acciones posteriores a la preparación.");
            Check(await db.Memberships.CountAsync(m=>ownIds.Contains(m.InitiativeId))==2
                &&await db.MembershipEvents.CountAsync(e=>ownIds.Contains(e.Membership.InitiativeId))==2
                &&await db.ParticipationRequests.CountAsync(q=>ownIds.Contains(q.InitiativeId))==1
                &&!await db.Projects.AnyAsync(p=>ownIds.Contains(p.SourceInitiativeId)),"Sin relaciones adicionales en fixtures no usados.");
            Check(await db.Memberships.CountAsync(m=>state.Members.Contains(m.Id)&&ownIds.Contains(m.InitiativeId)&&m.UserId==owner&&m.State=="active"&&m.JoinedAt==state.Created&&m.SourceRequestId==null)==2
                &&await db.MembershipEvents.CountAsync(e=>state.Events.Contains(e.Id)&&state.Members.Contains(e.MembershipId)&&e.Type=="joined"&&e.ActorId==owner&&e.RequestId==null&&e.OccurredAt==state.Created)==2
                &&await db.ParticipationRequests.AnyAsync(q=>q.Id==state.Request&&q.InitiativeId==state.History&&q.State=="cancelled"&&q.UpdatedAt==state.Created),"IDs y relaciones iniciales conocidos.");
            await using(var tx=await db.Database.BeginTransactionAsync())
            {
                await db.MembershipEvents.Where(e=>state.Events.Contains(e.Id)).ExecuteDeleteAsync();
                await db.Memberships.Where(m=>state.Members.Contains(m.Id)).ExecuteDeleteAsync();
                await db.ParticipationRequests.Where(q=>q.Id==state.Request).ExecuteDeleteAsync();
                await db.Initiatives.Where(i=>ownIds.Contains(i.Id)).ExecuteDeleteAsync();await tx.CommitAsync();
            }
            Check(state.Original==await UpgradeAudit.Fingerprint(connection),"14 tablas originales idénticas tras cancelar preparación no usada.");
            File.Delete(StatePath);Console.WriteLine("OK EF09 UI CANCEL: fixtures retirados; recorrido React no ejecutado.");return;
        }
        Check(!await db.Initiatives.AnyAsync(i=>i.Id==state.Eligible)&&!await db.Memberships.AnyAsync(m=>m.Id==state.Members[0])&&!await db.MembershipEvents.AnyAsync(e=>e.Id==state.Events[0]),"Elegible archivada y eliminada desde React: agregado inicial ausente.");
        var entry=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==state.History);
        Check(entry.Title==state.Prefix+" con historial"&&entry.OwnerId==owner&&entry.State=="archived"&&entry.Revision==1&&entry.CreatedAt==state.Created&&entry.UpdatedAt>state.Started,"Historial preservado, archivo único y fechas/revisión correctos.");
        var requestRow=await db.ParticipationRequests.AsNoTracking().SingleAsync(q=>q.Id==state.Request);
        Check(requestRow.InitiativeId==state.History&&requestRow.State=="cancelled"&&requestRow.UpdatedAt==state.Created,"Solicitud cancelada original conservada.");
        var period=await db.Memberships.AsNoTracking().SingleAsync(m=>m.Id==state.Members[1]);var joined=await db.MembershipEvents.AsNoTracking().SingleAsync(e=>e.Id==state.Events[1]);
        Check(period.InitiativeId==state.History&&period.UserId==owner&&period.State=="active"&&period.JoinedAt==state.Created
            &&joined.MembershipId==period.Id&&joined.ActorId==owner&&joined.Type=="joined"&&joined.OccurredAt==state.Created,"Periodo/evento originales intactos.");
        Check(await db.Memberships.CountAsync(m=>m.InitiativeId==state.History)==1&&await db.ParticipationRequests.CountAsync(q=>q.InitiativeId==state.History)==1
            &&await db.MembershipEvents.CountAsync(e=>e.Membership.InitiativeId==state.History)==1&&!await db.Projects.AnyAsync(p=>p.SourceInitiativeId==state.History),"Solo relaciones conocidas del fixture.");
        if(mode=="verify"){Console.WriteLine("OK EF09 UI VERIFY: borrado real y archivo con historial persistidos.");return;}
        var sessions=await db.Sessions.AsNoTracking().ToArrayAsync();
        Check(sessions.Length==1&&sessions[0].UserId==owner&&sessions[0].CreatedAt>=state.Started&&sessions[0].RevokedAt!=null,"Solo sesión Ana propia revocada.");
        await using(var tx=await db.Database.BeginTransactionAsync())
        {
            await db.MembershipEvents.Where(e=>e.Id==state.Events[1]).ExecuteDeleteAsync();await db.Memberships.Where(m=>m.Id==state.Members[1]).ExecuteDeleteAsync();
            await db.ParticipationRequests.Where(q=>q.Id==state.Request).ExecuteDeleteAsync();await db.Initiatives.Where(i=>i.Id==state.History).ExecuteDeleteAsync();
            await db.Sessions.Where(s=>s.Id==sessions[0].Id).ExecuteDeleteAsync();await tx.CommitAsync();
        }
        Check(state.Original==await UpgradeAudit.Fingerprint(connection),"14 tablas originales idénticas tras retirar solo fixtures/sesión propios.");
        File.Delete(StatePath);Console.WriteLine("OK EF09 UI CLEANUP: cero residuos.");
    }
    private static void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
