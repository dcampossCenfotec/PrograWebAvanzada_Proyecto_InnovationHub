using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Auditoría del recorrido React de creación/edición. No es un limpiador general.
internal static class WriteUiAudit
{
    private const string Database="InnovationHub_Final_Dev";
    private static readonly string StatePath=Path.Combine(Path.GetTempPath(),"innovation-hub-ef08-ui-state.json");
    private sealed record State(string Title,DateTimeOffset Started,string Original);
    internal static async Task RunAsync(string[] args)
    {
        if(!args.Contains("--confirm="+Database))throw new InvalidOperationException("Confirma solo Final_Dev.");
        var mode=args.Single(a=>a.StartsWith("--write-ui="))[11..];
        if(mode is not ("prepare" or "verify" or "cleanup"))throw new InvalidOperationException("Acción desconocida.");
        var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var builder=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if(builder.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or Database or "InnovationHub_Final_Test" or "InnovationHub_Final_Baseline"))throw new InvalidOperationException("Destino privado desconocido.");
        builder.InitialCatalog=Database;var connection=builder.ConnectionString;
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Migraciones demo completas.");
        if(mode=="prepare")
        {
            Require(!File.Exists(StatePath)&&await db.Sessions.CountAsync()==0,"No sobrescribir preparación ni sesiones ajenas.");
            var state=new State("EF08 UI "+Guid.NewGuid().ToString("N")[..10],DateTimeOffset.UtcNow,await UpgradeAudit.Fingerprint(connection));
            await File.WriteAllTextAsync(StatePath,JsonSerializer.Serialize(state));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(StatePath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
            Console.WriteLine("PREPARED_TITLE "+state.Title);return;
        }
        var saved=JsonSerializer.Deserialize<State>(await File.ReadAllTextAsync(StatePath))??throw new InvalidOperationException("Falta preparación propia.");
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");
        var entry=await db.Initiatives.AsNoTracking().Include(i=>i.InitiativeSkills).Include(i=>i.Tags).AsSplitQuery().SingleAsync(i=>i.Title==saved.Title+" actualizada");
        var members=await db.Memberships.AsNoTracking().Where(m=>m.InitiativeId==entry.Id).ToArrayAsync();
        Require(entry.OwnerId==owner&&entry.State=="published"&&entry.Revision==1&&entry.Visibility=="private"&&entry.CreatedAt>=saved.Started
            &&entry.UpdatedAt>entry.CreatedAt&&entry.EstimatedMembers==5,"Creación y única edición React persistidas con inmutables, revisión y privacidad esperadas.");
        Require(entry.InitiativeSkills.Count==2&&entry.Tags.OrderBy(t=>t.Position).Select(t=>t.Value).SequenceEqual(new[]{"pruebas","react"}),"Dos competencias y etiquetas ordenadas guardadas.");
        Require(members.Length==1&&members[0].UserId==owner&&members[0].State=="active"&&members[0].Role=="Propietario"&&members[0].SourceRequestId==null&&members[0].RetiredAt==null,"Solo periodo inicial del propietario.");
        var events=await db.MembershipEvents.AsNoTracking().Where(e=>e.MembershipId==members[0].Id).ToArrayAsync();
        Require(events.Length==1&&events[0].Type=="joined"&&events[0].ActorId==owner&&events[0].RequestId==null&&events[0].OccurredAt==entry.CreatedAt,"Solo evento inicial; editar no duplica historia.");
        Require(!await db.ParticipationRequests.AnyAsync(q=>q.InitiativeId==entry.Id)&&!await db.Projects.AnyAsync(p=>p.SourceInitiativeId==entry.Id),"Sin solicitudes, proyecto o historia ajenos a la prueba.");
        var old=(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText);var key=entry.TitleSortKey;
        InitiativeSearch.Apply(entry,entry.Tags.OrderBy(t=>t.Position).Select(t=>t.Value));
        Require(old==(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText)&&key is not null&&key.SequenceEqual(entry.TitleSortKey!),"Cuatro derivados correctos después de editar desde React.");
        Require(entry.Tags.All(t=>t.NormalizedValue==InitiativeSearch.TagKey(t.Value)),"Claves internas de etiquetas válidas.");
        if(mode=="verify"){Console.WriteLine("OK EF08 UI VERIFY: datos guardados en SQL; falta cerrar sesión y retirar fixture.");return;}
        var sessions=await db.Sessions.AsNoTracking().ToArrayAsync();
        var resumed=args.Contains("--include-expired-owner-session");
        Require(sessions.Length==(resumed?2:1)&&sessions.All(s=>s.UserId==owner&&s.CreatedAt>=saved.Started&&s.TokenHash.Length==64)
            &&sessions.Count(s=>s.RevokedAt!=null)==1&&sessions.Count(s=>s.RevokedAt==null&&s.ExpiresAt<DateTimeOffset.UtcNow)==(resumed?1:0),"Solo sesión Ana revocada, más una vencida únicamente con opción explícita.");
        await using(var tx=await db.Database.BeginTransactionAsync())
        {
            await db.MembershipEvents.Where(e=>e.Id==events[0].Id).ExecuteDeleteAsync();await db.Memberships.Where(m=>m.Id==members[0].Id).ExecuteDeleteAsync();
            await db.Initiatives.Where(i=>i.Id==entry.Id).ExecuteDeleteAsync();var ids=sessions.Select(s=>s.Id).ToArray();await db.Sessions.Where(s=>ids.Contains(s.Id)).ExecuteDeleteAsync();await tx.CommitAsync();
        }
        Require(saved.Original==await UpgradeAudit.Fingerprint(connection),"14 tablas originales idénticas a antes del recorrido; cero residuos.");
        File.Delete(StatePath);Console.WriteLine("OK EF08 UI CLEANUP: retirados únicamente iniciativa, periodo, evento y sesión propios de esta prueba.");
    }
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
