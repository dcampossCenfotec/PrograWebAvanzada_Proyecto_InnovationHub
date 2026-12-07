using System.Net.Http.Headers;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

internal static class ReadChecks
{
    internal static async Task RunAsync(string connection,IConfiguration config,string[] args)
    {
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Migraciones vigentes completas.");
        Require(await db.Users.CountAsync()==5&&await db.Sessions.CountAsync()==0&&await db.Initiatives.CountAsync()==8
            &&!await db.Users.AnyAsync(u=>u.PasswordHash!=null),"Test limpio para datos efímeros.");
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");var member=Guid.Parse("55555555-5555-4555-8555-555555555555");
        var outsider=Guid.Parse("33333333-3333-4333-8333-333333333333");var applicant=Guid.Parse("22222222-2222-4222-8222-222222222222");
        var skill=Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2");
        var sessions=new List<Guid>();var initiativeIds=new List<Guid>();var membershipIds=new List<Guid>();var requestIds=new List<Guid>();
        var tokens=new Dictionary<string,string>();var trace=new SqlTrace();var cases=new List<HttpCase>();WebApplication? host=null;
        var now=DateTimeOffset.Parse("2026-12-04T00:00:00.000Z");var protector=new SessionTokenProtector(config);
        try
        {
            foreach(var (name,id) in new[]{("owner",owner),("member",member),("outsider",outsider),("applicant",applicant),
                ("inactive",Guid.Parse("44444444-4444-4444-8444-444444444444")),("expired",owner),("revoked",owner)})
            {
                var token=protector.Create();tokens[name]=token;var sessionId=Guid.NewGuid();sessions.Add(sessionId);
                db.Sessions.Add(new Session {Id=sessionId,UserId=id,TokenHash=protector.Hash(token),CreatedAt=name=="expired"?now.AddHours(-1):now,
                    ExpiresAt=name=="expired"?now:DateTimeOffset.UtcNow.AddHours(1),RevokedAt=name=="revoked"?now:null});
            }
            var matrix=new Dictionary<string,Guid>();
            foreach(var visibility in new[]{"public","institutional","restricted","private"})
            {
                var entry=Add("Matriz EF07 "+visibility,visibility,"published",1,new[]{"EtiquetaOculta"+visibility});matrix[visibility]=entry.Id;
                AddMember(entry.Id,member,true);
            }
            var retired=Add("Retirada privada EF07","private","published",2,[]);AddMember(retired.Id,member,false);
            var archived=Add("Archivada con miembro EF07","private","archived",2,[]);AddMember(archived.Id,member,true);
            var draft=Add("Borrador con miembro EF07","private","draft",2,[]);AddMember(draft.Id,member,true);
            var stable=Enumerable.Range(0,25).Select(_=>Add("Paginación estable EF07","public","published",3,[]).Id).ToArray();
            foreach(var title in new[]{"Æther EF07","AEther EF07","øpera EF07","opera EF07","Straße EF07","Strasse EF07","Árbol EF07","Árbol EF07","a-b EF07","ab EF07","ΟΔΟΣ EF07","😀 EF07","\uE000 EF07"})Add(title,"public","published",2,[]);
            var pending=Guid.NewGuid();requestIds.Add(pending);
            db.ParticipationRequests.Add(new ParticipationRequest {Id=pending,InitiativeId=matrix["public"],ApplicantId=outsider,
                OfferedSkillId=Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa3"),Message="Mensaje temporal para comprobar capacidades.",
                Role="Colaboración",Availability="medium",State="pending",CreatedAt=now,UpdatedAt=now});
            await db.SaveChangesAsync();db.ChangeTracker.Clear();
            host=await StartHost();using var http=new HttpClient {BaseAddress=new Uri(host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single())};
            var publicList=await Get("?q=Matriz%20EF07",null,200);
            Require(Total(publicList)==1,"Visitante solo cuenta iniciativa pública antes de paginar.");
            var foreignList=await Get("?q=Matriz%20EF07","outsider",200);
            Require(Total(foreignList)==3,"Ajeno ve pública, institucional y resumen restringido, no privada.");
            var restricted=foreignList["data"]!.AsArray().Single(n=>n!["id"]!.GetValue<string>()==matrix["restricted"].ToString())!.AsObject();
            Require(restricted.Count==12&&!restricted.ContainsKey("owner")&&!restricted.ContainsKey("tags")&&!restricted.ContainsKey("createdAt")
                &&!restricted.ContainsKey("description")&&!restricted["access"]!["canViewDetails"]!.GetValue<bool>(),"Resumen restringido omite todas las propiedades privadas y conserva capacidades seguras.");
            foreach(var visibility in matrix.Keys)
            {
                await Get("/"+matrix[visibility],null,visibility switch{"public"=>200,"private"=>404,_=>401});
                await Get("/"+matrix[visibility],"outsider",visibility switch{"restricted"=>403,"private"=>404,_=>200});
                foreach(var actor in new[]{"owner","member"})
                {
                    var data=(await Get("/"+matrix[visibility],actor,200))["data"]!;
                    Require(data["memberCount"]!.GetValue<int>()==2&&data["availableSpaces"]!.GetValue<int>()==0,"Conteo activo supera estimación sin espacios negativos.");
                    Require(data["access"]!["canEdit"]!.GetValue<bool>()==(actor=="owner")&&!data["access"]!["canRequest"]!.GetValue<bool>(),"Capacidades por propietario o miembro.");
                }
            }
            foreach(var entry in new[]{archived,draft})
            {
                foreach(var actor in new string?[]{null,"member","outsider"})await Get("/"+entry.Id,actor,404);
                var data=(await Get("/"+entry.Id,"owner",200))["data"]!;
                Require(data["access"]!["canDelete"]!.GetValue<bool>(),"Propietario conserva permiso DELETE; no implica ausencia de historia.");
            }
            await Get("/"+retired.Id,"member",404);
            var memberList=await Get("?q=Matriz%20EF07","member",200);Require(Total(memberList)==4,"Miembro activo accede a privada en catálogo autorizado.");
            Require(Total(await Get("?q=EtiquetaOcultarestricted","outsider",200))==0,"Etiqueta restringida no filtra filas para ajeno.");
            Require(Total(await Get("?q=EtiquetaOcultarestricted","owner",200))==1,"Propietario sí busca sus etiquetas.");
            Require(Total(await Get("?q=TextoSecretoDescripcion","owner",200))==0,"Descripción no integra índice de búsqueda.");
            var byOwner=await Get("?q=Matriz%20EF07&ownerId="+owner,"outsider",200);
            Require(Total(byOwner)==2,"Filtrar dueño no revela propietario del resumen restringido.");
            var combined=await Get("?q=HUERTOS&type=idea&category=sustainability&skill="+skill+"&state=published&hasSpaces=true&ownerId="+owner,null,200);
            Require(Total(combined)==1&&combined["data"]![0]!["id"]!.GetValue<string>()=="10000000-0000-4000-8000-000000000001","Todos los filtros combinados conservan resultado seed.");
            foreach(var text in new[]{"Æther","AEther","øpera","opera","Straße","Strasse","a-b","ab"})
                Require(Total(await Get("?q="+Uri.EscapeDataString(text+" EF07"),null,200))==1,"Búsqueda binaria mantiene distinción: "+text);
            Require(Total(await Get("?q=ARBOL%20EF07",null,200))==2,"Tildes precompuestas y descompuestas equivalentes.");
            foreach(var text in new[]{".*","%_"})Require(Total(await Get("?q="+Uri.EscapeDataString(text),null,200))==0,"Metacaracteres buscados literalmente.");
            Require(Total(await Get("?category=no-existe",null,200))==0,"Categoría válida inexistente produce vacío.");
            Require(Total(await Get("?skill="+Guid.NewGuid(),null,200))==0,"Competencia válida inexistente produce vacío.");
            var noSpaces=await Get("?hasSpaces=false&size=50","owner",200);
            Require(noSpaces["data"]!.AsArray().All(n=>n!["availableSpaces"]!.GetValue<int>()==0),"hasSpaces=false incluye estimación igual o superada.");
            var hasPending=(await Get("/"+matrix["public"],"outsider",200))["data"]!;
            Require(!hasPending["access"]!["canRequest"]!.GetValue<bool>(),"Pendiente impide otra solicitud en capacidades.");
            var free=(await Get("/10000000-0000-4000-8000-000000000001","outsider",200))["data"]!;
            Require(free["access"]!["canRequest"]!.GetValue<bool>(),"Ajeno habilitado puede solicitar pública.");
            var converted=(await Get("/10000000-0000-4000-8000-000000000008","applicant",200))["data"]!;
            Require(converted["access"]!["canRequest"]!.GetValue<bool>()&&converted["memberCount"]!.GetValue<int>()==3,"Convertida acepta solicitudes; periodo retirado no cuenta como activo.");
            await Get("/mine",null,401);await Get("/mine?ownerId=otro","owner",400);
            var mine=await Get("/mine?size=50","owner",200);
            Require(Total(mine)==8+initiativeIds.Count&&mine["data"]!.AsArray().Any(n=>n!["state"]!.GetValue<string>()=="draft")
                &&mine["data"]!.AsArray().Any(n=>n!["state"]!.GetValue<string>()=="archived"),"Mine contiene solo propiedad e incluye borradores/archivadas.");
            Require(Total(await Get("/mine","member",200))==0,"Mine no significa pertenencia al equipo.");
            foreach(var sort in new[]{"createdAt","updatedAt","title","memberCount"})foreach(var direction in new[]{"asc","desc"})
            {
                if(sort=="title"&&direction=="asc")trace.Commands.Clear();
                await Get("?sort="+sort+"&order="+direction+"&size=50","owner",200);
                var titleTrace=args.SingleOrDefault(a=>a.StartsWith("--title-sql-trace="))?[18..];
                if(sort=="title"&&direction=="asc"&&titleTrace is not null)
                    await File.WriteAllTextAsync(titleTrace,string.Join("\n\n",trace.Commands.ToArray()));
            }
            foreach(var sort in new[]{"createdAt","updatedAt","title","state"})foreach(var direction in new[]{"asc","desc"})
                await Get("/mine?sort="+sort+"&order="+direction+"&size=50","owner",200);
            foreach(var direction in new[]{"asc","desc"})
            {
                var ids=new List<string>();
                for(var page=1;page<=4;page++)
                {
                    var response=await Get($"?q=PAGINACION%20estable%20EF07&sort=title&order={direction}&page={page}&size=10",null,200);
                    Require(Total(response)==25&&response["pagination"]!["totalPages"]!.GetValue<int>()==3,"Totales calculados antes de paginación.");
                    Require(response["data"]!.AsArray().Count==(page<3?10:page==3?5:0),"Página correcta o vacía fuera de rango.");
                    ids.AddRange(response["data"]!.AsArray().Select(n=>n!["id"]!.GetValue<string>()));
                }
                var expected=stable.Select(i=>i.ToString()).Order(StringComparer.Ordinal).ToArray();
                Require(ids.SequenceEqual(direction=="asc"?expected:expected.Reverse()),"Empate ordenado por UUID textual en "+direction);
            }
            await Get("?page=9007199254740991&size=1",null,200);
            foreach(var query in new[]{"page=0","page=01","size=51","page=9007199254740991&size=50","sort=email","order=ASC","state=archived","type=otro","hasSpaces=yes",
                "ownerId=mal","skill=mal","category=Bad_ID","q=x","q=uno&q=dos","q[$ne]=x","visibility=private","from=2026-11-03"})await Get("?"+query,"owner",400);
            await Get("/invalido","owner",400);await Get("/invalido?extra=1",null,400);await Get("/"+Guid.NewGuid(),null,404);
            await Get("/"+matrix["public"]+"?extra=1","owner",400);
            foreach(var actor in new[]{"invalid","inactive","expired","revoked","empty"})
            {
                await Get("",actor,401);await Get("/invalido",actor,401);
            }
            trace.Commands.Clear();await Get("?q=Matriz%20EF07&hasSpaces=false&sort=memberCount&size=2","outsider",200);
            var commands=trace.Commands.ToArray();
            Require(commands.Length==3&&commands.Any(c=>c.Contains("OFFSET",StringComparison.Ordinal)&&c.Contains("FETCH",StringComparison.Ordinal))
                &&commands.Any(c=>c.Contains("COUNT",StringComparison.Ordinal)),"Sesión/count/SELECT paginado: tres comandos, sin N+1.");
            var tracePath=args.SingleOrDefault(a=>a.StartsWith("--sql-trace="))?[12..];
            if(tracePath is not null)await File.WriteAllTextAsync(tracePath,string.Join("\n\n",commands));
            var export=args.SingleOrDefault(a=>a.StartsWith("--export="))?[9..];
            if(export is not null)
            {
                var entries=await db.Initiatives.AsNoTracking().Include(i=>i.InitiativeSkills).Include(i=>i.Tags).AsSplitQuery().ToListAsync();
                var memberships=await db.Memberships.AsNoTracking().ToListAsync();var requests=await db.ParticipationRequests.AsNoTracking().ToListAsync();
                var payload=new {cases,initiatives=entries.Select(i=>new {i.Id,i.OwnerId,i.Title,i.Type,i.Summary,i.Description,i.Problem,i.Beneficiaries,i.CategoryId,i.EstimatedMembers,i.Visibility,i.State,i.CreatedAt,i.UpdatedAt,
                    skillIds=i.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>s.SkillId),tags=i.Tags.OrderBy(t=>t.Position).Select(t=>t.Value)}),
                    memberships=memberships.Select(m=>new {m.Id,m.InitiativeId,m.UserId,m.Role,m.State,m.JoinedAt,m.RetiredAt,m.SourceRequestId}),
                    requests=requests.Select(q=>new {q.Id,q.InitiativeId,q.ApplicantId,q.OfferedSkillId,q.Message,q.Role,q.Availability,q.State,q.CreatedAt,q.UpdatedAt,q.DecidedAt,q.DecisionComment})};
                await File.WriteAllTextAsync(export,JsonSerializer.Serialize(payload,new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            }
            Console.WriteLine($"OK EF07 HTTP/SQL: {cases.Count} respuestas verificadas; permisos, estados, filtros, búsquedas, capacidades y paginación reales.");

            Initiative Add(string title,string visibility,string state,int estimated,string[] tags)
            {
                var entry=new Initiative {Id=Guid.NewGuid(),OwnerId=owner,Title=title,Type="idea",Summary="Resumen público temporal para comprobar EF07.",
                    Description="TextoSecretoDescripcion temporal de la iniciativa.",Problem="Problema temporal de integración.",Beneficiaries="Comunidad universitaria",CategoryId="education",
                    EstimatedMembers=estimated,Visibility=visibility,State=state,Revision=0,CreatedAt=now,UpdatedAt=now};
                InitiativeSearch.Apply(entry,tags);db.Initiatives.Add(entry);initiativeIds.Add(entry.Id);
                db.InitiativeSkills.Add(new InitiativeSkill {InitiativeId=entry.Id,SkillId=skill,Position=0});
                for(var i=0;i<tags.Length;i++)db.InitiativeTags.Add(new InitiativeTag {InitiativeId=entry.Id,Position=i,Value=tags[i],NormalizedValue=tags[i].ToLowerInvariant()});
                AddMember(entry.Id,owner,true);return entry;
            }
            void AddMember(Guid initiativeId,Guid userId,bool active)
            {
                var id=Guid.NewGuid();membershipIds.Add(id);db.Memberships.Add(new Membership {Id=id,InitiativeId=initiativeId,UserId=userId,
                    Role="Participante",State=active?"active":"retired",JoinedAt=now,RetiredAt=active?null:now.AddHours(1)});
            }
            async Task<JsonObject> Get(string suffix,string? actor,int status)
            {
                using var request=new HttpRequestMessage(HttpMethod.Get,"/api/initiatives"+suffix);
                if(actor is not null)request.Headers.TryAddWithoutValidation("Authorization",actor=="empty"?"":actor=="invalid"?"Bearer roto":"Bearer "+tokens[actor]);
                using var response=await http.SendAsync(request);var raw=await response.Content.ReadAsStringAsync();
                Require((int)response.StatusCode==status,$"HTTP {status}: {suffix} / {actor??"visitor"}");
                var json=JsonNode.Parse(raw)?.AsObject()??throw new InvalidOperationException("Respuesta JSON requerida.");
                foreach(var field in new[]{"email","emailNormalized","passwordHash","tokenHash","revision","titleNormalized","publicSearchText","searchText","titleSortKey"})
                    Require(!raw.Contains("\""+field+"\"",StringComparison.Ordinal),"Sin campo interno "+field);
                if(status>=400)Require(json["error"]?["code"] is not null&&json["error"]?["fields"] is JsonObject,"Error con envelope contractual.");
                cases.Add(new("/api/initiatives"+suffix,actor,status,json.DeepClone()));return json;
            }
        }
        finally
        {
            if(host is not null)await host.DisposeAsync();
            await db.ParticipationRequests.Where(q=>requestIds.Contains(q.Id)).ExecuteDeleteAsync();
            await db.Memberships.Where(m=>membershipIds.Contains(m.Id)).ExecuteDeleteAsync();
            await db.Initiatives.Where(i=>initiativeIds.Contains(i.Id)).ExecuteDeleteAsync();
            await db.Sessions.Where(s=>sessions.Contains(s.Id)).ExecuteDeleteAsync();
            Require(await db.Initiatives.CountAsync()==8&&await db.Memberships.CountAsync()==12&&await db.ParticipationRequests.CountAsync()==5
                &&await db.Sessions.CountAsync()==0,"Limpieza exacta: ocho iniciativas seed, doce periodos, cinco solicitudes y cero sesiones.");
        }
        async Task<WebApplication> StartHost()
        {
            var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../servidor-net"));
            var builder=WebApplication.CreateBuilder(new WebApplicationOptions {ContentRootPath=root,EnvironmentName="Development",ApplicationName=typeof(InitiativesController).Assembly.GetName().Name});
            builder.Configuration.AddConfiguration(config);builder.Logging.ClearProviders();builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddDbContext<InnovationHubContext>(o=>o.UseSqlServer(connection).AddInterceptors(trace));builder.Services.AddContractApi(builder.Configuration);
            var app=builder.Build();app.UseContractApi();app.MapControllers();await app.StartAsync();return app;
        }
    }
    private static int Total(JsonObject value)=>value["pagination"]!["total"]!.GetValue<int>();
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);if(!label.StartsWith("Sin campo interno"))Console.WriteLine("PASS "+label);}
    private sealed record HttpCase(string Path,string? Actor,int Status,JsonNode Body);
}
