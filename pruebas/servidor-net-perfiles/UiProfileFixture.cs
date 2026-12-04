using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Solo prepara datos efímeros para recorrer React real; no sustituye el verificador Test.
internal static class UiProfileFixture
{
    private const string Database="InnovationHub_Final_Dev";
    private const string StatePath="/private/tmp/innovation-hub-ef06/ui-state.json";
    private const string Password="PerfilTemporal2026!"; // Cuenta sintética eliminada al terminar.
    private sealed record State(string Nonce, string Email, Guid[] Skills);
    public static async Task RunAsync(string[] args)
    {
        if(!args.Contains("--confirm="+Database)) throw new InvalidOperationException("Confirma exclusivamente Final_Dev.");
        var action=args.Single(a=>a.StartsWith("--ui-fixture="))[13..];
        if(action is not ("prepare" or "verify" or "cleanup")) throw new InvalidOperationException("Acción desconocida.");
        var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var connection=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if(connection.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or "InnovationHub_Final_Dev" or "InnovationHub_Final_Test" or "InnovationHub_Final_Baseline"))
            throw new InvalidOperationException("Destino privado no permitido.");
        connection.InitialCatalog=Database;
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection.ConnectionString).Options);
        if(action=="prepare")
        {
            Require(!File.Exists(StatePath),"No sobrescribir una preparación pendiente.");
            Require(await db.Users.CountAsync()==5&&await db.Skills.CountAsync()==10&&await db.Sessions.CountAsync()==0,"Demo limpia antes de preparar.");
            var nonce=Guid.NewGuid().ToString("N")[..12];
            var state=new State(nonce,$"ef06.ui.{nonce}@example.test",Enumerable.Range(0,55).Select(_=>Guid.NewGuid()).ToArray());
            await File.WriteAllTextAsync(StatePath,JsonSerializer.Serialize(state));
            if(!OperatingSystem.IsWindows()) File.SetUnixFileMode(StatePath,UnixFileMode.UserRead|UnixFileMode.UserWrite);
            db.Skills.AddRange(state.Skills.Select((id,i)=>new Skill {Id=id,Name=$"ZZ EF06 {nonce} {i+1:D3}",NameNormalized=$"zz ef06 {nonce} {i+1:D3}",Active=true}));
            await db.SaveChangesAsync();
            using var http=new HttpClient {BaseAddress=new Uri("http://127.0.0.1:5080")};
            using var response=await http.PostAsJsonAsync("/api/auth/register",new {firstName="Perfil",lastName="EF06",memberType="student",email=state.Email,password=Password,passwordConfirmation=Password,termsAccepted=true});
            Require(response.StatusCode==System.Net.HttpStatusCode.Created,"Cuenta temporal registrada por API real.");
            var json=await response.Content.ReadFromJsonAsync<JsonObject>()??throw new InvalidOperationException("JSON requerido.");
            var token=json["data"]?["accessToken"]?.GetValue<string>()??throw new InvalidOperationException("Token requerido.");
            http.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer",token);
            using var logout=await http.PostAsync("/api/auth/logout",null);
            Require(logout.StatusCode==System.Net.HttpStatusCode.NoContent,"Sesión de preparación revocada.");
            Console.WriteLine($"PREPARED email={state.Email}; lastSkill=ZZ EF06 {nonce} 055; activeSkills=65");
            return;
        }
        var saved=JsonSerializer.Deserialize<State>(await File.ReadAllTextAsync(StatePath))??throw new InvalidOperationException("Estado requerido.");
        Require(saved.Email==$"ef06.ui.{saved.Nonce}@example.test"&&saved.Nonce.Length==12&&saved.Skills.Length==55,"Estado sintético válido.");
        var user=await db.Users.SingleOrDefaultAsync(u=>u.Email==saved.Email);
        if(action=="verify")
        {
            Require(user is not null,"Cuenta React persistida.");
            var id=user!.Id;
            Require(user.FirstName=="Perfil"&&user.LastName=="EF06"&&user.Career=="QA web avanzada"&&user.Bio=="Perfil verificado desde React con SQL real.","Escalares guardados desde React.");
            Require((await db.UserInterests.Where(i=>i.UserId==id).OrderBy(i=>i.Position).Select(i=>i.Value).ToArrayAsync()).SequenceEqual(new[]{"pruebas","web"}),"Intereses persistidos desde React.");
            Require(await db.UserSkills.AnyAsync(s=>s.UserId==id&&s.SkillId==Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa1")&&s.Level=="intermediate"),"Competencia guardada desde React.");
            Require(await db.Skills.CountAsync(s=>s.Active)==65,"Catálogo temporal mantiene 65 activas.");
            Require(await db.Sessions.CountAsync(s=>s.UserId==id)==2&&!await db.Sessions.AnyAsync(s=>s.UserId==id&&s.RevokedAt==null),"Sesiones de preparación y React cerradas.");
            Console.WriteLine("OK UI SQL: perfil, intereses, competencia y cierre persistidos.");
            return;
        }
        await using var transaction=await db.Database.BeginTransactionAsync();
        if(user is not null)
        {
            Require(user.FirstName=="Perfil"&&user.LastName=="EF06","No borrar una identidad ajena.");
            await db.Sessions.Where(s=>s.UserId==user.Id).ExecuteDeleteAsync();
            await db.UserSkills.Where(s=>s.UserId==user.Id).ExecuteDeleteAsync();
            await db.UserInterests.Where(s=>s.UserId==user.Id).ExecuteDeleteAsync();
            db.Users.Remove(user);await db.SaveChangesAsync();
        }
        var removed=await db.Skills.Where(s=>saved.Skills.Contains(s.Id)&&s.Name.StartsWith("ZZ EF06 "+saved.Nonce+" ")).ExecuteDeleteAsync();
        Require(removed==55,"Eliminar solo las 55 competencias exactas del estado temporal.");
        await transaction.CommitAsync();
        Require(await db.Users.CountAsync()==5&&await db.Skills.CountAsync()==10&&await db.Sessions.CountAsync()==0,"Seed demo restaurado.");
        File.Delete(StatePath);
        Console.WriteLine("CLEAN: cuenta, sesiones y 55 competencias efímeras eliminadas; seed original.");
    }
    private static void Require(bool condition,string message)
    {
        if(!condition)throw new InvalidOperationException(message);
        Console.WriteLine("PASS "+message);
    }
}
