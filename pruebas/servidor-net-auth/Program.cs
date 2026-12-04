using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using InnovationHub.ServidorNet.Controllers;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Infraestructura;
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

if (args.Contains("--verify-ui"))
{
    await UiVerification.RunAsync(args);
    return;
}

const string testName = "InnovationHub_Final_Test";
if (!args.Contains("--confirm=" + testName)) throw new InvalidOperationException("Confirma exclusivamente Final_Test.");
var privateConfig = new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3")
    .AddEnvironmentVariables().Build();
var connection = new SqlConnectionStringBuilder(privateConfig.GetConnectionString("InnovationHub"));
if (connection.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test"
    or "InnovationHub_Final_Dev" or "InnovationHub_Final_Baseline" or testName))
    throw new InvalidOperationException("Conexión privada ajena a los destinos permitidos.");
connection.InitialCatalog = testName;
var options = new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection.ConnectionString).Options;
await using var db = new InnovationHubContext(options);
Require(db.Database.GetDbConnection().Database == testName, "Destino SQL exclusivo confirmado.");
Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()), "Migraciones completas.");
Require(await db.Users.CountAsync() == 5 && await db.Sessions.CountAsync() == 0
    && !await db.Users.AnyAsync(u => u.PasswordHash != null), "Test comienza con HasData limpio; no se elimina actividad ajena.");

var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../servidor-net"));
var prefix = "ef05." + Guid.NewGuid().ToString("N");
var password = "Clave9!" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
var email = prefix + "@example.test";
var tokenKey = privateConfig["Token:Key"] ?? throw new InvalidOperationException("Falta Token:Key privada.");
var protector = new SessionTokenProtector(privateConfig);
var hasher = new ScryptPasswordHasher();
var count = 0;
WebApplication? host = null, changedKeyHost = null;
bool rejectConstraint = false;
try
{
    host = await StartHost(tokenKey);
    using var http = Client(host);
    var registration = Registration(email);
    var created = await Send(http, "POST", "/api/auth/register", registration);
    Expect(created, 201);
    var userId = Guid.Parse(created.Body!["data"]!["user"]!["id"]!.GetValue<string>());
    var token = Token(created);
    Require(created.Location == "/api/users/" + userId && token.Length == 43, "Registro 201, Location y token opaco.");
    Require(created.Body!["data"]!["user"]!.AsObject().Select(k => k.Key).ToHashSet()
        .SetEquals(["id","firstName","lastName","memberType","email"]), "DTO de sesión sin campos privados.");
    Require(created.Body["data"]!["user"]!["firstName"]!.GetValue<string>() == "Ana"
        && created.Body["data"]!["user"]!["lastName"]!.GetValue<string>() == "Prueba", "Nombres recortados.");
    var saved = await db.Users.AsNoTracking().SingleAsync(u => u.Id == userId);
    Require(saved.EmailNormalized == email && hasher.Verify(password, saved.PasswordHash)
        && saved.PasswordHash != password && saved.Availability == "medium", "Registro persiste scrypt y valores iniciales.");
    var session = await db.Sessions.AsNoTracking().SingleAsync(s => s.UserId == userId);
    Require(session.TokenHash == protector.Hash(token) && session.TokenHash.Length == 64
        && session.ExpiresAt - session.CreatedAt == TimeSpan.FromMinutes(480), "SQL conserva HMAC de 64 hex y expiración de ocho horas.");
    Require(session.TokenHash != Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token))), "Token:Key participa realmente en el hash.");
    var me = await Send(http, "GET", "/api/auth/me", bearer:token);
    Expect(me, 200);
    Require(me.Body!["data"]!["email"]!.GetValue<string>() == email
        && me.Body["data"]!["skills"]!.AsArray().Count == 0
        && me.Body["data"]!["interests"]!.AsArray().Count == 0
        && me.Body["data"]!["career"] is null && me.Body["data"]!["avatarUrl"] is null,
        "Me incluye correo propio, arrays vacíos y nulos contractuales.");
    Require(me.Body["data"]!["createdAt"]!.GetValue<string>() == saved.CreatedAt.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'"),
        "Fechas UTC con milisegundos coinciden con SQL.");
    var usersBefore = await db.Users.CountAsync(); var sessionsBefore = await db.Sessions.CountAsync();
    foreach (var (field,value) in new (string,JsonNode?)[] {
        ("firstName",JsonValue.Create("A")), ("lastName",JsonValue.Create("P")),
        ("memberType",JsonValue.Create("admin")), ("email",JsonValue.Create("invalido")),
        ("password",JsonValue.Create("sin-numeros")), ("password",JsonValue.Create("12345678901")),
        ("password",JsonValue.Create("corta1")), ("password",JsonValue.Create(new string('a',129)+"9")),
        ("passwordConfirmation",JsonValue.Create("no-coincide")), ("termsAccepted",JsonValue.Create(false)),
        ("id",JsonValue.Create(Guid.NewGuid().ToString())), ("career",JsonValue.Create("No permitida")) })
    {
        var invalid = registration.DeepClone().AsObject(); invalid[field] = value;
        Expect(await Send(http,"POST","/api/auth/register",invalid),400,"VALIDATION_ERROR");
    }
    Expect(await Send(http,"POST","/api/auth/register",new JsonObject()),400,"VALIDATION_ERROR");
    Expect(await Send(http,"POST","/api/auth/register",raw:"[]"),400,"VALIDATION_ERROR");
    Expect(await Send(http,"POST","/api/auth/register",raw:"{\"firstName\":"),400,"INVALID_JSON");
    Expect(await Send(http,"POST","/api/auth/register"),400,"VALIDATION_ERROR");
    Require(await db.Users.CountAsync()==usersBefore && await db.Sessions.CountAsync()==sessionsBefore,
        "Entradas inválidas no crean usuario ni sesión.");
    var duplicate = Registration("  " + email.ToUpperInvariant() + "  ");
    Expect(await Send(http,"POST","/api/auth/register",duplicate),409,"EMAIL_ALREADY_EXISTS");
    Require(await db.Users.CountAsync()==usersBefore && await db.Sessions.CountAsync()==sessionsBefore,
        "Duplicado normalizado no deja sesión huérfana.");

    var login = await Send(http,"POST","/api/auth/login",new {email="  "+email.ToUpperInvariant()+"  ",password});
    Expect(login,200); var secondToken=Token(login);
    Require(secondToken!=token, "Cada inicio crea un token independiente.");
    var bad = await Send(http,"POST","/api/auth/login",new {email,password="incorrecta"});
    Expect(bad,401,"INVALID_CREDENTIALS");
    var unknown = await Send(http,"POST","/api/auth/login",new {email=prefix+".unknown@example.test",password});
    Expect(unknown,401,"INVALID_CREDENTIALS");
    Require(JsonNode.DeepEquals(bad.Body,unknown.Body), "Correo desconocido y clave incorrecta son indistinguibles.");
    Expect(await Send(http,"POST","/api/auth/login",new {email,password=""}),400,"VALIDATION_ERROR");
    Expect(await Send(http,"POST","/api/auth/login",new {email,password,id="no-permitido"}),400,"VALIDATION_ERROR");
    await db.Users.Where(u=>u.Id==userId).ExecuteUpdateAsync(s=>s.SetProperty(u=>u.Active,false));
    var inactive=await Send(http,"POST","/api/auth/login",new {email,password});
    Expect(inactive,401,"INVALID_CREDENTIALS");
    Require(JsonNode.DeepEquals(bad.Body,inactive.Body),"Usuario inactivo no se distingue de otras credenciales inválidas.");
    Expect(await Send(http,"GET","/api/auth/me",bearer:token),401,"AUTHENTICATION_REQUIRED");
    await db.Users.Where(u=>u.Id==userId).ExecuteUpdateAsync(s=>s.SetProperty(u=>u.Active,true));
    Expect(await Send(http,"POST","/api/auth/login",new {email="ana.owner@example.test",password}),401,"INVALID_CREDENTIALS");
    foreach(var header in new string?[]{null,"","Basic abc","bearer "+token,"Bearer  "+token,"Bearer a","Bearer "+token+"=","Bearer "+new string('a',513)})
        Expect(await Send(http,"GET","/api/auth/me",authorization:header),401,"AUTHENTICATION_REQUIRED");
    var altered=(token[0]=='A'?"B":"A")+token[1..];
    Expect(await Send(http,"GET","/api/auth/me",bearer:altered),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"POST","/api/auth/logout",new {extra=true},token),400,"VALIDATION_ERROR");
    Expect(await Send(http,"GET","/api/auth/me",bearer:token),200);
    var logout=await Send(http,"POST","/api/auth/logout",bearer:token); Expect(logout,204);
    Require(logout.Text.Length==0,"Logout 204 carece de cuerpo.");
    Expect(await Send(http,"GET","/api/auth/me",bearer:token),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"POST","/api/auth/logout",bearer:token),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"GET","/api/auth/me",bearer:secondToken),200);
    Require((await db.Sessions.AsNoTracking().SingleAsync(s=>s.Id==session.Id)).RevokedAt is not null,
        "La revocación queda persistida en SQL y solo afecta la sesión actual.");

    var expiryLogin=await Send(http,"POST","/api/auth/login",new {email,password}); Expect(expiryLogin,200);
    var expiredToken=Token(expiryLogin); var expiredHash=protector.Hash(expiredToken);
    var now=DateTimeOffset.UtcNow;
    await db.Sessions.Where(s=>s.TokenHash==expiredHash).ExecuteUpdateAsync(s=>s
        .SetProperty(x=>x.CreatedAt,now.AddMinutes(-10)).SetProperty(x=>x.ExpiresAt,now.AddMinutes(-1)));
    Expect(await Send(http,"GET","/api/auth/me",bearer:expiredToken),401,"SESSION_EXPIRED");
    Require(await db.Sessions.AnyAsync(s=>s.TokenHash==expiredHash && s.RevokedAt==null),
        "La expiración se rechaza aunque la fila aún exista.");

    changedKeyHost=await StartHost(Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
    using(var changedClient=Client(changedKeyHost))
        Expect(await Send(changedClient,"GET","/api/auth/me",bearer:secondToken),401,"AUTHENTICATION_REQUIRED");
    Expect(await Send(http,"GET","/api/auth/me",bearer:secondToken),200);
    Require(true,"Cambiar Token:Key impide resolver el token; la clave original sigue aceptándolo.");

    var raceEmail=prefix+".race@example.test";
    var raced=await Task.WhenAll(Send(http,"POST","/api/auth/register",Registration(raceEmail)),
        Send(http,"POST","/api/auth/register",Registration(raceEmail)));
    Require(raced.Select(x=>x.Status).Order().SequenceEqual([201,409]),"Dos registros concurrentes: un 201 y un 409.");
    var raceUser=await db.Users.AsNoTracking().SingleAsync(u=>u.EmailNormalized==raceEmail);
    Require(await db.Sessions.CountAsync(s=>s.UserId==raceUser.Id)==1,"La carrera deja un usuario y una sesión.");

    // Fallo SQL real controlado: comprueba rollback del INSERT de usuario junto a sesión.
    await db.Database.ExecuteSqlRawAsync("ALTER TABLE Sessions WITH NOCHECK ADD CONSTRAINT CK_EF05_RejectSessions CHECK (1=0)");
    rejectConstraint=true;
    var rollbackEmail=prefix+".rollback@example.test";
    Expect(await Send(http,"POST","/api/auth/register",Registration(rollbackEmail)),500,"INTERNAL_ERROR");
    Require(!await db.Users.AnyAsync(u=>u.EmailNormalized==rollbackEmail),"Fallo SQL al insertar sesión revierte también el usuario.");
    await db.Database.ExecuteSqlRawAsync("ALTER TABLE Sessions DROP CONSTRAINT CK_EF05_RejectSessions");
    rejectConstraint=false;

    foreach(var memberType in new[]{"professor","administrative","graduate","external"})
    {
        var input=Registration(prefix+"."+memberType+"@example.test");input["memberType"]=memberType;
        Expect(await Send(http,"POST","/api/auth/register",input),201);
    }
    Console.WriteLine($"OK EF05: {count} comprobaciones HTTP/SQL reales; sin secretos en salida.");
}
finally
{
    if(changedKeyHost is not null) await changedKeyHost.DisposeAsync();
    if(host is not null) await host.DisposeAsync();
    if(rejectConstraint) await db.Database.ExecuteSqlRawAsync("ALTER TABLE Sessions DROP CONSTRAINT CK_EF05_RejectSessions");
    // Solo filas nuevas con el prefijo irrepetible de esta ejecución; fixtures intactos.
    var ids=await db.Users.Where(u=>u.EmailNormalized.StartsWith(prefix)).Select(u=>u.Id).ToArrayAsync();
    await db.Sessions.Where(s=>ids.Contains(s.UserId)).ExecuteDeleteAsync();
    await db.Users.Where(u=>ids.Contains(u.Id)).ExecuteDeleteAsync();
    Require(await db.Users.CountAsync()==5 && await db.Sessions.CountAsync()==0
        && !await db.Users.AnyAsync(u=>u.PasswordHash!=null),"Limpieza: seed original y cero sesiones, sin actividad de prueba persistente.");
}

JsonObject Registration(string account) => new() { ["firstName"]=" Ana ",["lastName"]=" Prueba ",
    ["memberType"]="student",["email"]=account,["password"]=password,["passwordConfirmation"]=password,["termsAccepted"]=true };

async Task<WebApplication> StartHost(string key)
{
    var builder=WebApplication.CreateBuilder(new WebApplicationOptions { ContentRootPath=root,
        EnvironmentName="Development",ApplicationName=typeof(AuthController).Assembly.GetName().Name });
    builder.Configuration.AddInMemoryCollection(new Dictionary<string,string?>{["Token:Key"]=key,["Client:Origin"]="http://localhost:5173"});
    builder.Logging.ClearProviders();
    builder.WebHost.UseUrls("http://127.0.0.1:0");
    builder.Services.AddDbContext<InnovationHubContext>(o=>o.UseSqlServer(connection.ConnectionString));
    builder.Services.AddContractApi(builder.Configuration);
    var app=builder.Build(); app.UseContractApi();app.MapControllers();await app.StartAsync();return app;
}
static HttpClient Client(WebApplication host)
{
    var url=host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
    return new HttpClient{BaseAddress=new Uri(url),Timeout=TimeSpan.FromSeconds(30)};
}
async Task<Reply> Send(HttpClient client,string method,string path,object? body=null,string? bearer=null,string? raw=null,string? authorization=null)
{
    using var request=new HttpRequestMessage(new HttpMethod(method),path);
    if(body is not null) request.Content=JsonContent.Create(body);
    if(raw is not null) request.Content=new StringContent(raw,Encoding.UTF8,"application/json");
    if(bearer is not null) request.Headers.TryAddWithoutValidation("Authorization","Bearer "+bearer);
    else if(authorization is not null) request.Headers.TryAddWithoutValidation("Authorization",authorization);
    using var response=await client.SendAsync(request);
    var text=await response.Content.ReadAsStringAsync();
    if(text.Contains("passwordHash",StringComparison.OrdinalIgnoreCase)||text.Contains(password,StringComparison.Ordinal)
        ||text.Contains("tokenHash",StringComparison.OrdinalIgnoreCase)||text.Contains("stackTrace",StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("Se filtró un dato privado en respuesta; salida omitida.");
    return new((int)response.StatusCode,text.Length>0?JsonNode.Parse(text):null,response.Headers.Location?.ToString(),text);
}
void Expect(Reply response,int status,string? code=null)
{
    if(response.Status!=status) throw new InvalidOperationException($"Esperado HTTP {status}; observado {response.Status}. Respuesta omitida para proteger datos.");
    if(code is not null && (response.Body?["error"]?["code"]?.GetValue<string>()!=code
        ||response.Body["error"]?["fields"] is not JsonObject))
        throw new InvalidOperationException($"Error contractual esperado: {code}; respuesta omitida.");
    count++;Console.WriteLine($"PASS HTTP {status}"+(code is null?"":" "+code));
}
void Require(bool condition,string label)
{
    if(!condition) throw new InvalidOperationException(label);
    Console.WriteLine("PASS "+label);
}
static string Token(Reply response)=>response.Body!["data"]!["accessToken"]!.GetValue<string>();
internal sealed record Reply(int Status,JsonNode? Body,string? Location,string Text);
