using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

internal static class UiReadAudit
{
    private const string Target="InnovationHub_Final_Dev";
    private static readonly string FileName=Path.Combine(Path.GetTempPath(),"innovation-hub-ef07-ui-state.json");
    private sealed record State(DateTimeOffset Started,string Fingerprint);
    internal static async Task RunAsync(string[] args)
    {
        if(!args.Contains("--confirm="+Target))throw new InvalidOperationException("Confirma solo Final_Dev.");
        var mode=args.Single(a=>a.StartsWith("--ui-audit="))[11..];
        if(mode is not ("prepare" or "cleanup"))throw new InvalidOperationException("Acción desconocida.");
        var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var builder=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if(builder.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or Target or "InnovationHub_Final_Test" or "InnovationHub_Final_Baseline"))throw new InvalidOperationException("Destino privado desconocido.");
        builder.InitialCatalog=Target;var connection=builder.ConnectionString;
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        if(mode=="prepare")
        {
            Require(!File.Exists(FileName)&&await db.Sessions.CountAsync()==0,"No sobrescribir prueba pendiente ni sesiones ajenas.");
            var state=new State(DateTimeOffset.UtcNow,await UpgradeAudit.Fingerprint(connection));
            await File.WriteAllTextAsync(FileName,JsonSerializer.Serialize(state));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(FileName,UnixFileMode.UserRead|UnixFileMode.UserWrite);
            Console.WriteLine("READY UI: Ana propietaria y Carla ajena; usar la contraseña demo privada, sin cambiar perfiles ni iniciativas.");return;
        }
        var saved=JsonSerializer.Deserialize<State>(await File.ReadAllTextAsync(FileName))??throw new InvalidOperationException("Falta estado previo.");
        var sessions=await db.Sessions.AsNoTracking().ToListAsync();
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");var outsider=Guid.Parse("33333333-3333-4333-8333-333333333333");
        var resumed=args.Contains("--include-expired-carla-session");
        var expected=resumed?3:2;
        var expired=sessions.Where(s=>s.UserId==outsider&&s.RevokedAt==null&&s.ExpiresAt<DateTimeOffset.UtcNow).ToArray();
        Require(sessions.Count==expected&&sessions.Count(s=>s.UserId==owner)==1&&sessions.Count(s=>s.UserId==outsider)==expected-1
            &&sessions.All(s=>s.CreatedAt>=saved.Started&&s.TokenHash.Length==64)
            &&(resumed?expired.Length==1:expired.Length==0)
            &&sessions.Count(s=>s.RevokedAt!=null)==2,"Sesiones UI exactas: dos revocadas y, solo con opción explícita, una de Carla vencida sin revocar.");
        var ids=sessions.Select(s=>s.Id).ToArray();
        Require(await db.Sessions.Where(s=>ids.Contains(s.Id)).ExecuteDeleteAsync()==expected,"Retiradas solo las sesiones identificadas del recorrido UI.");
        Require(saved.Fingerprint==await UpgradeAudit.Fingerprint(connection),"Todas las 14 tablas originales coinciden con antes del recorrido UI.");
        Require(await db.Sessions.CountAsync()==0,"Cero sesiones temporales restantes.");File.Delete(FileName);
        Console.WriteLine("OK EF07 UI: sesiones comprobadas/limpiadas; datos originales intactos.");
    }
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
