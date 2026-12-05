using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using InnovationHub.ServidorNet.Controllers;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Infraestructura;
using InnovationHub.ServidorNet.Modelos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

if(args.Any(a=>a.StartsWith("--ui-fixture="))) { await UiProfileFixture.RunAsync(args); return; }

const string testName="InnovationHub_Final_Test";
if(!args.Contains("--confirm="+testName))throw new InvalidOperationException("Confirma exclusivamente Final_Test.");
var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
var connection=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
if(connection.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or "InnovationHub_Final_Dev"
    or "InnovationHub_Final_Baseline" or testName))throw new InvalidOperationException("Conexión privada ajena a destinos permitidos.");
connection.InitialCatalog=testName;
var options=new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection.ConnectionString).Options;
await using var db=new InnovationHubContext(options);
Require(db.Database.GetDbConnection().Database==testName,"Destino exclusivo Test.");
Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Migraciones finales completas.");
Require(await db.Users.CountAsync()==5&&await db.Skills.CountAsync()==10&&await db.Sessions.CountAsync()==0
    &&!await db.Users.AnyAsync(u=>u.PasswordHash!=null),"Test limpio; no se borra actividad ajena.");
var prefix="ef06."+Guid.NewGuid().ToString("N");
var password="Clave9!"+Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
var skillIds=Enumerable.Range(0,56).Select(_=>Guid.NewGuid()).ToArray();
var trace=new SqlTrace();
var count=0;bool rejectConstraint=false;WebApplication? host=null;
try
{
    db.Skills.AddRange(skillIds.Select((id,i)=>new Skill {Id=id,Name=$"ZZ EF06 {prefix} {i:D3}",
        NameNormalized=$"zz ef06 {prefix} {i:D3}",Active=i!=55}));
    await db.SaveChangesAsync();db.ChangeTracker.Clear();
    host=await StartHost();using var http=Client(host);
    var categories=await Send(http,"GET","/api/categories");Expect(categories,200);
    Require(categories.Body!["data"]!.AsArray().Count==8&&!categories.Body.AsObject().ContainsKey("pagination"),"Ocho categorías públicas sin paginación.");
    Expect(await Send(http,"GET","/api/categories?extra=1"),400,"INVALID_QUERY");
    var page1=await Send(http,"GET","/api/skills?size=50&page=1");Expect(page1,200);
    var page2=await Send(http,"GET","/api/skills?size=50&page=2");Expect(page2,200);
    var firstPage=page1.Body??throw new InvalidOperationException("La primera página debe contener JSON.");
    var secondPage=page2.Body??throw new InvalidOperationException("La segunda página debe contener JSON.");
    Require(firstPage["data"]!.AsArray().Count==50&&secondPage["data"]!.AsArray().Count==15
        &&firstPage["pagination"]!["total"]!.GetValue<int>()==65
        &&firstPage["pagination"]!["totalPages"]!.GetValue<int>()==2,"Catálogo real de 65 competencias en dos páginas.");
    var all=firstPage["data"]!.AsArray().Concat(secondPage["data"]!.AsArray()).ToArray();
    Require(all.Select(n=>n!["id"]!.GetValue<string>()).Distinct().Count()==65
        &&!all.Any(n=>n!["id"]!.GetValue<string>()==skillIds[55].ToString()),"Páginas sin duplicados; competencia inactiva oculta.");
    var design=await Send(http,"GET","/api/skills?q=DISE%C3%91O");Expect(design,200);
    Require(design.Body!["data"]!.AsArray().Count==1&&design.Body["data"]![0]!["name"]!.GetValue<string>()=="Diseño","Búsqueda de competencias normaliza tildes y mayúsculas.");
    var literal=await Send(http,"GET","/api/skills?q=%25_");Expect(literal,200);
    Require(literal.Body!["data"]!.AsArray().Count==0,"Porcentaje y guion bajo se buscan literalmente.");
    foreach(var query in new[]{"size=51","size=0","page=0","page=01","q=a","q=ab&q=cd","sort=name","page=9007199254740992"})
        Expect(await Send(http,"GET","/api/skills?"+query),400,"INVALID_QUERY");
    var outside=await Send(http,"GET","/api/skills?page=9007199254740991&size=1");Expect(outside,200);
    Require(outside.Body!["data"]!.AsArray().Count==0&&outside.Body["pagination"]!["total"]!.GetValue<int>()==65,"Página muy posterior devuelve vacío con total real sin overflow SQL.");

    var actors=new List<(Guid Id,string Token)>();
    for(var i=0;i<3;i++)
    {
        var created=await Send(http,"POST","/api/auth/register",new {firstName="Empate",lastName="EF06",memberType="student",
            email=$"{prefix}.{i}@example.test",password,passwordConfirmation=password,termsAccepted=true});Expect(created,201);
        actors.Add((Guid.Parse(created.Body!["data"]!["user"]!["id"]!.GetValue<string>()),created.Body["data"]!["accessToken"]!.GetValue<string>()));
    }
    var actor=actors[0];var other=actors[1];
    Expect(await Send(http,"GET","/api/users"),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"GET","/api/users/invalid"),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"GET","/api/users/invalid",token:actor.Token),400,"VALIDATION_ERROR");
    Expect(await Send(http,"GET","/api/users/"+Guid.NewGuid(),token:actor.Token),404,"NOT_FOUND");
    Expect(await Send(http,"GET","/api/users/44444444-4444-4444-8444-444444444444",token:actor.Token),404,"NOT_FOUND");
    for(var i=0;i<actors.Count;i++)
    {
        var profile=Profile();profile["bio"]=prefix;profile["availability"]=i==0?"high":"medium";
        Expect(await Send(http,"PUT","/api/users/me",profile,actors[i].Token),200);
    }
    var own=await Send(http,"GET","/api/users/"+actor.Id,token:actor.Token);Expect(own,200);
    Require(own.Body!["data"]!.AsObject().ContainsKey("email"),"Detalle propio incluye email.");
    var third=await Send(http,"GET","/api/users/"+actor.Id,token:other.Token);Expect(third,200);
    Require(!third.Body!["data"]!.AsObject().ContainsKey("email")&&third.Body["data"]!.AsObject().ContainsKey("avatarUrl"),"Detalle de tercero omite email y conserva campos nulos.");
    var directory=await Send(http,"GET","/api/users?size=50",token:actor.Token);Expect(directory,200);
    Require(directory.Body!["pagination"]!["total"]!.GetValue<int>()==7
        &&directory.Body["data"]!.AsArray().All(n=>!n!.AsObject().ContainsKey("email")),"Directorio de activos omite todos los correos, incluso el propio.");
    var expected=actors.Select(a=>a.Id.ToString()).Order(StringComparer.Ordinal).ToArray();
    var ties=await Send(http,"GET","/api/users?q="+prefix+"&sort=lastName&order=asc&size=50",token:actor.Token);Expect(ties,200);
    Require(ties.Body!["data"]!.AsArray().Select(n=>n!["id"]!.GetValue<string>()).SequenceEqual(expected),"Empates se ordenan por UUID textual, no por uniqueidentifier SQL.");
    var reverse=await Send(http,"GET","/api/users?q="+prefix+"&sort=lastName&order=desc&size=50",token:actor.Token);Expect(reverse,200);
    Require(reverse.Body!["data"]!.AsArray().Select(n=>n!["id"]!.GetValue<string>()).SequenceEqual(expected.Reverse()),"Desempate descendente coherente.");
    var paged=await Send(http,"GET","/api/users?q="+prefix+"&size=1&page=2",token:actor.Token);Expect(paged,200);
    Require(paged.Body!["data"]!.AsArray().Count==1&&paged.Body["pagination"]!["total"]!.GetValue<int>()==3,"Paginación de usuarios se aplica después de filtros y antes de materializar.");
    var filtered=await Send(http,"GET","/api/users?q="+prefix+"&availability=high&skill="+skillIds[0]+"&career="+Uri.EscapeDataString("ingeniería qa"),token:actor.Token);Expect(filtered,200);
    Require(filtered.Body!["data"]!.AsArray().Count==1&&filtered.Body["data"]![0]!["id"]!.GetValue<string>()==actor.Id.ToString(),"Filtros combinados por texto, carrera, competencia y disponibilidad.");
    var unaccented=await Send(http,"GET","/api/users?career="+Uri.EscapeDataString("ingenieria qa"),token:actor.Token);Expect(unaccented,200);
    Require(unaccented.Body!["data"]!.AsArray().Count==0,"Búsqueda de usuarios conserva tildes a diferencia del catálogo normalizado.");
    var unknownSkill=await Send(http,"GET","/api/users?skill="+Guid.NewGuid(),token:actor.Token);Expect(unknownSkill,200);
    Require(unknownSkill.Body!["data"]!.AsArray().Count==0,"Competencia UUID inexistente produce listado vacío.");
    foreach(var query in new[]{"extra=1","q=x","q=ab&q=cd","skill=no-uuid","sort=email","order=ASC","availability=otro","career=x","size=51"})
        Expect(await Send(http,"GET","/api/users?"+query,token:actor.Token),400,"INVALID_QUERY");
    foreach(var sort in new[]{"firstName","lastName","career","createdAt"})
        foreach(var order in new[]{"asc","desc"})Expect(await Send(http,"GET","/api/users?sort="+sort+"&order="+order,token:actor.Token),200);
    var beyond=await Send(http,"GET","/api/users?page=9007199254740991&size=1",token:actor.Token);Expect(beyond,200);
    Require(beyond.Body!["data"]!.AsArray().Count==0,"Página extrema de usuarios vacía sin cast a int.");

    var reordered=Profile();reordered["skills"]=JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[1],level="advanced"},new{skillId=skillIds[0],level="basic"}});
    reordered["interests"]=JsonSerializer.SerializeToNode(new[]{"  Segundo  ","Primero"});
    var updated=await Send(http,"PUT","/api/users/me",reordered,actor.Token);Expect(updated,200);
    Require(updated.Body!["data"]!["skills"]![0]!["skillId"]!.GetValue<string>()==skillIds[1].ToString()
        &&updated.Body["data"]!["interests"]![0]!.GetValue<string>()=="Segundo","Reordenar competencias/intereses conserva posiciones y recorta valores.");
    var persisted=await db.UserSkills.AsNoTracking().Where(s=>s.UserId==actor.Id).OrderBy(s=>s.Position).ToListAsync();
    Require(persisted.Select(s=>s.SkillId).SequenceEqual(new[]{skillIds[1],skillIds[0]}),"Orden M:N persistido en SQL.");
    var me=await Send(http,"GET","/api/auth/me",token:actor.Token);Expect(me,200);
    Require(JsonNode.DeepEquals(me.Body!["data"],updated.Body!["data"]),"Auth me refleja el perfil guardado y sus listas.");
    foreach(var (field,value) in new (string,JsonNode?)[]{
        ("email",JsonValue.Create("inmutable@example.test")),("id",JsonValue.Create(Guid.NewGuid().ToString())),
        ("createdAt",JsonValue.Create("2026-01-01T00:00:00.000Z")),("password",JsonValue.Create("NoPermitida2026")),
        ("firstName",JsonValue.Create("a")),("lastName",JsonValue.Create("b")),("memberType",JsonValue.Create("admin")),
        ("availability",JsonValue.Create("otro")),("career",JsonValue.Create("a")),("bio",JsonValue.Create(new string('x',601))),
        ("portfolioUrl",JsonValue.Create("ftp://example.test")),("skills",null),("interests",null),
        ("interests",JsonSerializer.SerializeToNode(new[]{"Café","CAFÉ"})),
        ("interests",JsonSerializer.SerializeToNode(Enumerable.Range(0,16).Select(i=>"i"+i))),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[0],level="basic"},new{skillId=skillIds[0],level="advanced"}})),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId=Guid.NewGuid(),level="basic"}})),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[55],level="basic"}})),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId="no-uuid",level="basic"}})),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[0],level="experto"}})),
        ("skills",JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[0],level="basic",name="extra"}})),
        ("skills",JsonSerializer.SerializeToNode(Enumerable.Range(0,21).Select(i=>new{skillId=skillIds[i],level="basic"})))})
    {
        var invalid=reordered.DeepClone().AsObject();invalid[field]=value;
        Expect(await Send(http,"PUT","/api/users/me",invalid,actor.Token),400,"VALIDATION_ERROR");
    }
    var incomplete=reordered.DeepClone().AsObject();incomplete.Remove("bio");
    Expect(await Send(http,"PUT","/api/users/me",incomplete,actor.Token),400,"VALIDATION_ERROR");
    Expect(await Send(http,"PUT","/api/users/me",reordered),401,"AUTHENTICATION_REQUIRED");
    var unchanged=await Send(http,"GET","/api/auth/me",token:actor.Token);Expect(unchanged,200);
    Require(JsonNode.DeepEquals(unchanged.Body,me.Body),"Todos los rechazos conservan perfil, fechas y listas sin cambios parciales.");
    var max=Profile();max["skills"]=JsonSerializer.SerializeToNode(Enumerable.Range(0,20).Select(i=>new{skillId=skillIds[i],level="intermediate"}));
    max["interests"]=JsonSerializer.SerializeToNode(Enumerable.Range(0,15).Select(i=>"Interés "+i));
    Expect(await Send(http,"PUT","/api/users/me",max,actor.Token),200);
    var cleared=Profile();cleared["career"]=null;cleared["bio"]=null;cleared["portfolioUrl"]=null;
    cleared["interests"]=new JsonArray();cleared["skills"]=new JsonArray();
    var empty=await Send(http,"PUT","/api/users/me",cleared,actor.Token);Expect(empty,200);
    Require(empty.Body!["data"]!["skills"]!.AsArray().Count==0&&empty.Body["data"]!["interests"]!.AsArray().Count==0
        &&empty.Body["data"]!["career"] is null&&await db.UserSkills.CountAsync(s=>s.UserId==actor.Id)==0
        &&await db.UserInterests.CountAsync(i=>i.UserId==actor.Id)==0,"PUT elimina listas previas y permite null reales.");
    Expect(await Send(http,"PUT","/api/users/me",reordered,actor.Token),200);
    var beforeFailure=await Send(http,"GET","/api/auth/me",token:actor.Token);Expect(beforeFailure,200);
    await db.Database.ExecuteSqlRawAsync("ALTER TABLE UserInterests WITH NOCHECK ADD CONSTRAINT CK_EF06_RejectInterests CHECK (1=0)");rejectConstraint=true;
    var failing=Profile();failing["firstName"]="Cambiar";
    Expect(await Send(http,"PUT","/api/users/me",failing,actor.Token),500,"INTERNAL_ERROR");
    var afterFailure=await Send(http,"GET","/api/auth/me",token:actor.Token);Expect(afterFailure,200);
    Require(JsonNode.DeepEquals(beforeFailure.Body,afterFailure.Body),"Fallo SQL de segunda fase revierte escalares, fecha, competencias e intereses.");
    await db.Database.ExecuteSqlRawAsync("ALTER TABLE UserInterests DROP CONSTRAINT CK_EF06_RejectInterests");rejectConstraint=false;
    trace.Commands.Clear();
    Expect(await Send(http,"GET","/api/users?q="+prefix+"&size=1&page=2",token:actor.Token),200);
    var commands=trace.Commands.ToArray();
    Require(commands.Length<=3&&commands.Any(s=>s.Contains("OFFSET")&&s.Contains("FETCH")&&s.Contains("WHERE")&&s.Contains("ORDER BY")),
        "SQL real aplica filtros/página/orden y proyección sin N+1 (sesión, count y consulta).");
    var tracePath=args.SingleOrDefault(a=>a.StartsWith("--sql-trace=",StringComparison.Ordinal))?[12..];
    if(tracePath is not null)await File.WriteAllTextAsync(tracePath,string.Join("\n\n",commands));
    Console.WriteLine($"OK EF06: {count} respuestas HTTP y aserciones SQL reales; catálogo >50, privacidad, filtros y actualización atómica.");
}
finally
{
    if(host is not null)await host.DisposeAsync();
    if(rejectConstraint)await db.Database.ExecuteSqlRawAsync("ALTER TABLE UserInterests DROP CONSTRAINT CK_EF06_RejectInterests");
    var ids=await db.Users.Where(u=>u.EmailNormalized.StartsWith(prefix)).Select(u=>u.Id).ToArrayAsync();
    await db.Sessions.Where(s=>ids.Contains(s.UserId)).ExecuteDeleteAsync();
    await db.Users.Where(u=>ids.Contains(u.Id)).ExecuteDeleteAsync();
    await db.Skills.Where(s=>skillIds.Contains(s.Id)&&s.NameNormalized.StartsWith("zz ef06 "+prefix)).ExecuteDeleteAsync();
    Require(await db.Users.CountAsync()==5&&await db.Skills.CountAsync()==10&&await db.Sessions.CountAsync()==0,
        "Limpieza deja seed original y cero sesiones; sin catálogo temporal.");
}

JsonObject Profile()=>new(){["firstName"]="Empate",["lastName"]="EF06",["memberType"]="student",["career"]=" Ingeniería QA ",
    ["bio"]=prefix,["interests"]=JsonSerializer.SerializeToNode(new[]{"QA","Colaboración"}),["availability"]="high",
    ["portfolioUrl"]="https://example.test/portfolio",["skills"]=JsonSerializer.SerializeToNode(new[]{new{skillId=skillIds[0],level="intermediate"},new{skillId=skillIds[1],level="advanced"}})};
async Task<WebApplication> StartHost()
{
    var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../servidor-net"));
    var builder=WebApplication.CreateBuilder(new WebApplicationOptions{ContentRootPath=root,EnvironmentName="Development",ApplicationName=typeof(AuthController).Assembly.GetName().Name});
    builder.Configuration.AddConfiguration(config);builder.Logging.ClearProviders();builder.WebHost.UseUrls("http://127.0.0.1:0");
    builder.Services.AddDbContext<InnovationHubContext>(o=>o.UseSqlServer(connection.ConnectionString).AddInterceptors(trace));
    builder.Services.AddContractApi(builder.Configuration);
    var app=builder.Build();app.UseContractApi();app.MapControllers();await app.StartAsync();return app;
}
static HttpClient Client(WebApplication app)=>new(){BaseAddress=new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single()),Timeout=TimeSpan.FromSeconds(30)};
async Task<Reply> Send(HttpClient client,string method,string path,object? body=null,string? token=null)
{
    using var request=new HttpRequestMessage(new HttpMethod(method),path);
    if(body is not null)request.Content=JsonContent.Create(body);
    if(token is not null)request.Headers.TryAddWithoutValidation("Authorization","Bearer "+token);
    using var response=await client.SendAsync(request);var text=await response.Content.ReadAsStringAsync();
    if(text.Contains(password,StringComparison.Ordinal)||text.Contains("passwordHash",StringComparison.OrdinalIgnoreCase)
        ||text.Contains("tokenHash",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Dato privado en respuesta; salida omitida.");
    return new((int)response.StatusCode,text.Length>0?JsonNode.Parse(text):null);
}
void Expect(Reply response,int status,string? code=null)
{
    if(response.Status!=status)throw new InvalidOperationException($"Esperado HTTP {status}; observado {response.Status}. Respuesta omitida para proteger datos.");
    if(code is not null&&(response.Body?["error"]?["code"]?.GetValue<string>()!=code||response.Body["error"]?["fields"] is not JsonObject))
        throw new InvalidOperationException($"Error contractual esperado: {code}; respuesta omitida.");
    count++;Console.WriteLine($"PASS HTTP {status}"+(code is null?"":" "+code));
}
void Require(bool condition,string label){if(!condition)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
internal sealed record Reply(int Status,JsonNode? Body);
