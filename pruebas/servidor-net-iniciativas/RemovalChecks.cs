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
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

internal static class RemovalChecks
{
    internal static async Task RunAsync(string connection,IConfiguration config,string[] args)
    {
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        Check((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Cinco migraciones completas.");
        Check(await db.Initiatives.CountAsync()==8&&await db.Users.CountAsync()==5&&await db.Sessions.CountAsync()==0&&!await db.Users.AnyAsync(u=>u.PasswordHash!=null),"Test limpia; sin actividad ajena.");
        var original=await UpgradeAudit.Fingerprint(connection);
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");var other=Guid.Parse("33333333-3333-4333-8333-333333333333");
        var skill=Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2");
        var now=DateTimeOffset.UtcNow;now=new(now.Ticks-now.Ticks%TimeSpan.TicksPerMillisecond,TimeSpan.Zero);
        var created=now.AddMinutes(-1);var clock=new WriteClock(now);var gate=new RemovalGate();var pair=new WriteConcurrency();
        var ids=new Dictionary<string,Guid>();var sessions=new List<Guid>();var tokens=new Dictionary<string,string>();var cases=new List<object>();
        WebApplication? host=null;HttpClient? client=null;var count=0;JsonNode? fixtureData=null;
        try
        {
            var protector=new SessionTokenProtector(config);
            foreach(var (actor,user) in new[]{("owner",owner),("outsider",other)})
            {
                var token=protector.Create();tokens[actor]=token;var id=Guid.NewGuid();sessions.Add(id);
                db.Sessions.Add(new Session{Id=id,UserId=user,TokenHash=protector.Hash(token),CreatedAt=created,ExpiresAt=now.AddDays(1)});
            }
            foreach(var key in new[]{"validation","delete-public","delete-private","delete-draft","delete-archived","archive-published","archive-forming_team","archive-converted","archive-draft","archive-archived",
                "request-pending","request-accepted","request-rejected","request-cancelled","retired-member","extra-event","wrong-actor","missing-event","missing-period","converted-alone","project-alone",
                "rollback-delete","rollback-archive","race-relation-first","race-delete-first","race-archive-edit"})
                await Fixture(key);
            await db.SaveChangesAsync();db.ChangeTracker.Clear();fixtureData=await ExportFixtures();
            var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../servidor-net"));
            var builder=WebApplication.CreateBuilder(new WebApplicationOptions{ContentRootPath=root,EnvironmentName="Development",ApplicationName=typeof(InitiativesController).Assembly.GetName().Name});
            builder.Configuration.AddConfiguration(config);builder.Logging.ClearProviders();builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddDbContext<InnovationHubContext>(o=>o.UseSqlServer(connection).AddInterceptors(gate,pair));
            builder.Services.AddContractApi(builder.Configuration);builder.Services.AddSingleton<TimeProvider>(clock);
            host=builder.Build();host.UseContractApi();host.MapControllers();await host.StartAsync();
            client=new(){BaseAddress=new Uri(host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single())};
            foreach(var operation in new[]{"DELETE","POST"})
            {
                var suffix=operation=="POST"?"/archive":"";var path="/api/initiatives/"+ids["validation"]+suffix;
                await Send(operation,path,null,401);
                await Send(operation,path,"outsider",403);
                await Send(operation,"/api/initiatives/invalido"+suffix,"owner",400,"VALIDATION_ERROR");
                await Send(operation,"/api/initiatives/"+Guid.NewGuid()+suffix,"owner",404,"NOT_FOUND");
                await Send(operation,path+"?force=true","owner",400,"INVALID_QUERY");
                await Send(operation,path+"?a=1&a=2","owner",400,"INVALID_QUERY");
                await Send(operation,path,"owner",400,"VALIDATION_ERROR","{}");
                await Send(operation,path,"owner",400,"VALIDATION_ERROR","[]");
                await Send(operation,path,"owner",400,"VALIDATION_ERROR","texto","text/plain");
                await Send(operation,path,"owner",400,"INVALID_JSON","{");
            }
            foreach(var state in new[]{"published","forming_team","converted","draft","archived"})
            {
                var id=ids["archive-"+state];var before=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==id);
                var children=await Related(id);
                var archived=await Send("POST","/api/initiatives/"+id+"/archive","owner",200);
                Check(archived.Body!["data"]!.AsObject().Count==3&&archived.Body["data"]!["id"]!.GetValue<string>()==id.ToString()
                    &&archived.Body["data"]!["state"]!.GetValue<string>()=="archived"&&archived.Body["data"]!["operation"]!.GetValue<string>()=="archived","Archivo tiene DTO exacto de tres campos.");
                var after=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==id);
                Check(after.State=="archived"&&after.Revision==before.Revision+(state=="archived"?0:1)
                    &&after.CreatedAt==before.CreatedAt&&after.UpdatedAt==(state=="archived"?before.UpdatedAt:clock.Value),"Archivo cambia solo estado/fecha/revisión una vez: "+state);
                Check(children==await Related(id),"Archivo conserva todas las relaciones: "+state);
                var fingerprint=await UpgradeAudit.Fingerprint(connection);clock.Value=clock.Value.AddSeconds(1);
                await Send("POST","/api/initiatives/"+id+"/archive","owner",200);
                Check(fingerprint==await UpgradeAudit.Fingerprint(connection),"Repetir archivo no cambia fecha/revisión ni filas.");
                var detail=await Send("GET","/api/initiatives/"+id,"owner",200);
                Check(!detail.Body!["data"]!["access"]!["canEdit"]!.GetValue<bool>()&&!detail.Body["data"]!["access"]!["canArchive"]!.GetValue<bool>()&&detail.Body["data"]!["access"]!["canDelete"]!.GetValue<bool>(),"Capacidades tras archivo son contractuales.");
                await Send("GET","/api/initiatives/"+id,null,404);
                await Send("PUT","/api/initiatives/"+id,"owner",409,"STATE_CONFLICT",Body().ToJsonString());
                var catalog=await Send("GET","/api/initiatives?ownerId="+owner+"&size=50","owner",200);
                Check(!catalog.Body!["data"]!.AsArray().Any(n=>n!["id"]!.GetValue<string>()==id.ToString()),"Archivada sale del catálogo.");
            }
            foreach(var name in new[]{"delete-public","delete-private","delete-draft","delete-archived"})
            {
                var id=ids[name];await Send("DELETE","/api/initiatives/"+id,"owner",204);
                Check(!await db.Initiatives.AnyAsync(i=>i.Id==id)&&!await db.Memberships.AnyAsync(m=>m.InitiativeId==id)
                    &&!await db.MembershipEvents.AnyAsync(e=>e.Membership.InitiativeId==id)&&!await db.InitiativeSkills.AnyAsync(s=>s.InitiativeId==id)
                    &&!await db.InitiativeTags.AnyAsync(t=>t.InitiativeId==id),"DELETE retira agregado inicial completo: "+name);
                await Send("GET","/api/initiatives/"+id,"owner",404);await Send("DELETE","/api/initiatives/"+id,"owner",404);
            }
            foreach(var name in new[]{"request-pending","request-accepted","request-rejected","request-cancelled","retired-member","extra-event","wrong-actor","missing-event","missing-period","converted-alone","project-alone"})
            {
                var id=ids[name];var before=await UpgradeAudit.Fingerprint(connection);
                await Send("DELETE","/api/initiatives/"+id,"owner",409,"INITIATIVE_HAS_HISTORY");
                Check(before==await UpgradeAudit.Fingerprint(connection),"Historial rechaza sin archivar ni cambiar fechas/revisión: "+name);
            }
            var rollbackId=ids["rollback-delete"];var rollbackBefore=await UpgradeAudit.Fingerprint(connection);
            await Sql("CREATE TRIGGER TR_EF09_DeleteRollback ON Initiatives AFTER DELETE AS BEGIN IF EXISTS(SELECT 1 FROM deleted WHERE Id='"+rollbackId+"') THROW 51009, 'EF09 rollback inducido', 1; END");
            try{await Send("DELETE","/api/initiatives/"+rollbackId,"owner",500,"INTERNAL_ERROR",export:false);}
            finally{await Sql("DROP TRIGGER IF EXISTS TR_EF09_DeleteRollback");}
            Check(rollbackBefore==await UpgradeAudit.Fingerprint(connection),"Fallo SQL posterior a borrar hijos revierte evento, periodo, listas, iniciativa y revisión.");
            var archiveId=ids["rollback-archive"];
            await Sql("ALTER TABLE Initiatives WITH NOCHECK ADD CONSTRAINT CK_EF09_ArchiveRollback CHECK(Id<>'"+archiveId+"' OR State<>'archived')");
            try{await Send("POST","/api/initiatives/"+archiveId+"/archive","owner",500,"INTERNAL_ERROR",export:false);}
            finally{await Sql("ALTER TABLE Initiatives DROP CONSTRAINT CK_EF09_ArchiveRollback");}
            Check(rollbackBefore==await UpgradeAudit.Fingerprint(connection),"Fallo SQL de archivo revierte estado/fecha/revisión.");
            // Una relación confirma primero mientras DELETE conserva una revisión anterior.
            var relationId=ids["race-relation-first"];gate.Arm(relationId,EntityState.Modified);
            var deleting=Raw("DELETE","/api/initiatives/"+relationId,"owner");
            await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20));
            await using(var writer=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options))
            {
                await using var tx=await writer.Database.BeginTransactionAsync();
                var entity=await writer.Initiatives.SingleAsync(i=>i.Id==relationId);entity.Revision++;entity.UpdatedAt=clock.Value;
                await writer.SaveChangesAsync();writer.ParticipationRequests.Add(Request(relationId,"pending"));await writer.SaveChangesAsync();await tx.CommitAsync();
            }
            var committed=await UpgradeAudit.Fingerprint(connection);gate.Release();var rejected=await deleting;count++;
            Check(rejected.Status==409&&rejected.Body!["error"]!["code"]!.GetValue<string>()=="INITIATIVE_HAS_HISTORY","Relación confirma primero: DELETE revalida y conserva historia.");
            Check(committed==await UpgradeAudit.Fingerprint(connection),"DELETE perdedor no cambia ninguna fila confirmada por relación.");
            // DELETE confirma primero; un escritor que leyó antes debe perder su revisión.
            var deletedId=ids["race-delete-first"];
            await using(var writer=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options))
            {
                var stale=await writer.Initiatives.SingleAsync(i=>i.Id==deletedId);stale.Revision++;stale.UpdatedAt=clock.Value;
                gate.Arm(deletedId,EntityState.Deleted);var deleteWinner=Raw("DELETE","/api/initiatives/"+deletedId,"owner");
                await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(20));var saving=writer.SaveChangesAsync();
                gate.Release();var winner=await deleteWinner;count++;Check(winner.Status==204&&winner.Raw.Length==0,"DELETE confirma primero con 204 vacío.");
                try{await saving;throw new InvalidOperationException("El escritor obsoleto no puede confirmar.");}
                catch(DbUpdateConcurrencyException){Check(!await db.ParticipationRequests.AnyAsync(q=>q.InitiativeId==deletedId),"Escritor con revisión anterior pierde; ninguna relación huérfana.");}
            }
            var raceId=ids["race-archive-edit"];pair.Arm();
            var race=await Task.WhenAll(Raw("POST","/api/initiatives/"+raceId+"/archive","owner"),Raw("PUT","/api/initiatives/"+raceId,"owner",Body().ToJsonString()));pair.Disarm();count+=2;
            Check(race.Count(x=>x.Status==200)==1&&race.Count(x=>x.Status==409)==1,"Archive/PUT misma revisión: un 200 y un 409.");
            Check(race.Single(x=>x.Status==409).Body!["error"]!["code"]!.GetValue<string>()=="CONCURRENT_MODIFICATION","Carrera usa conflicto contractual.");
            if(args.SingleOrDefault(a=>a.StartsWith("--removal-export="))?[17..] is {} export)
                await File.WriteAllTextAsync(export,JsonSerializer.Serialize(new{fixtures=fixtureData,cases},JsonOptions()));
            Console.WriteLine($"OK EF09 HTTP/SQL: {count} respuestas; archivo, DELETE, historial, rollback y carreras reales.");
        }
        finally
        {
            gate.Release();pair.Disarm();client?.Dispose();if(host is not null)await host.DisposeAsync();db.ChangeTracker.Clear();var own=ids.Values.ToArray();
            await db.MembershipEvents.Where(e=>db.Memberships.Where(m=>own.Contains(m.InitiativeId)).Select(m=>m.Id).Contains(e.MembershipId)).ExecuteDeleteAsync();
            await db.Memberships.Where(m=>own.Contains(m.InitiativeId)).ExecuteDeleteAsync();
            await db.ParticipationRequests.Where(q=>own.Contains(q.InitiativeId)).ExecuteDeleteAsync();
            await db.ProjectTechnologies.Where(t=>own.Contains(t.Project.SourceInitiativeId)).ExecuteDeleteAsync();
            await db.Projects.Where(p=>own.Contains(p.SourceInitiativeId)).ExecuteDeleteAsync();
            await db.Initiatives.Where(i=>own.Contains(i.Id)).ExecuteDeleteAsync();await db.Sessions.Where(s=>sessions.Contains(s.Id)).ExecuteDeleteAsync();
            Check(original==await UpgradeAudit.Fingerprint(connection),"Limpieza exacta: 14 tablas originales idénticas; sin residuos.");
        }
        async Task Fixture(string name)
        {
            var id=Guid.NewGuid();ids[name]=id;var state=name.StartsWith("archive-")?name[8..]:name=="delete-draft"?"draft":name=="delete-archived"?"archived":name=="converted-alone"?"converted":"published";
            var initiative=new Initiative{Id=id,OwnerId=owner,Title="EF09 "+name,Type="idea",Summary="Iniciativa sintética para verificar archivo y borrado.",Description="Datos desechables exclusivos de la prueba HTTP y SQL real.",Problem="Verificar que el historial permanezca protegido.",Beneficiaries="Comunidad de prueba",CategoryId="education",EstimatedMembers=4,Visibility=name=="delete-private"?"private":"public",State=state,CreatedAt=created,UpdatedAt=created,Revision=0};
            InitiativeSearch.Apply(initiative,["ef09"]);db.Initiatives.Add(initiative);db.InitiativeSkills.Add(new(){InitiativeId=id,SkillId=skill,Position=0});
            db.InitiativeTags.Add(new(){InitiativeId=id,Position=0,Value="ef09",NormalizedValue=InitiativeSearch.TagKey("ef09")});
            if(name!="missing-period")
            {
                var member=new Membership{Id=Guid.NewGuid(),InitiativeId=id,UserId=owner,Role="Propietario",State="active",JoinedAt=created};
                db.Memberships.Add(member);
                if(name!="missing-event")db.MembershipEvents.Add(new(){Id=Guid.NewGuid(),MembershipId=member.Id,ActorId=name=="wrong-actor"?other:owner,Type="joined",OccurredAt=created});
                if(name=="extra-event")db.MembershipEvents.Add(new(){Id=Guid.NewGuid(),MembershipId=member.Id,ActorId=owner,Type="retired",OccurredAt=created});
                if(name=="retired-member")db.Memberships.Add(new(){Id=Guid.NewGuid(),InitiativeId=id,UserId=other,Role="Colaborador",State="retired",JoinedAt=created,RetiredAt=created});
            }
            if(name.StartsWith("request-"))db.ParticipationRequests.Add(Request(id,name[8..]));
            if(name is "project-alone" or "archive-converted")db.Projects.Add(new(){Id=Guid.NewGuid(),SourceInitiativeId=id,Name="Proyecto EF09",Description="Proyecto sintético para conservar historia al archivar.",Objective="Conservar la referencia histórica sin borrarla.",State="planning",StartDate=DateOnly.FromDateTime(created.UtcDateTime),CreatedAt=created,UpdatedAt=created});
        }
        ParticipationRequest Request(Guid id,string state)=>new(){Id=Guid.NewGuid(),InitiativeId=id,ApplicantId=other,OfferedSkillId=skill,Message="Solicitud sintética para verificar historia.",Role="Colaborador",Availability="medium",State=state,CreatedAt=created,UpdatedAt=created,DecidedAt=state is "accepted" or "rejected"?created:null};
        async Task<string> Related(Guid id)=>JsonSerializer.Serialize(new{
            memberships=await db.Memberships.AsNoTracking().Where(m=>m.InitiativeId==id).OrderBy(m=>m.Id).Select(m=>new{m.Id,m.UserId,m.State,m.JoinedAt,m.RetiredAt,m.SourceRequestId}).ToArrayAsync(),
            events=await db.MembershipEvents.AsNoTracking().Where(e=>e.Membership.InitiativeId==id).OrderBy(e=>e.Id).Select(e=>new{e.Id,e.MembershipId,e.Type,e.ActorId,e.RequestId,e.OccurredAt}).ToArrayAsync(),
            requests=await db.ParticipationRequests.AsNoTracking().Where(q=>q.InitiativeId==id).OrderBy(q=>q.Id).Select(q=>new{q.Id,q.State,q.UpdatedAt}).ToArrayAsync(),
            projects=await db.Projects.AsNoTracking().Where(p=>p.SourceInitiativeId==id).Select(p=>new{p.Id,p.State,p.UpdatedAt}).ToArrayAsync(),
            skills=await db.InitiativeSkills.Where(s=>s.InitiativeId==id).OrderBy(s=>s.Position).Select(s=>s.SkillId).ToArrayAsync(),
            tags=await db.InitiativeTags.Where(t=>t.InitiativeId==id).OrderBy(t=>t.Position).Select(t=>t.Value).ToArrayAsync()});
        async Task<JsonNode> ExportFixtures()
        {
            var own=ids.Values.ToArray();var data=new{
                initiatives=await db.Initiatives.AsNoTracking().Where(i=>own.Contains(i.Id)).Select(i=>new{i.Id,i.OwnerId,i.Title,i.Type,i.Summary,i.Description,i.Problem,i.Beneficiaries,i.CategoryId,i.EstimatedMembers,i.Visibility,i.State,i.Revision,i.CreatedAt,i.UpdatedAt,skillIds=i.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>s.SkillId).ToArray(),tags=i.Tags.OrderBy(t=>t.Position).Select(t=>t.Value).ToArray()}).ToArrayAsync(),
                memberships=await db.Memberships.AsNoTracking().Where(m=>own.Contains(m.InitiativeId)).Select(m=>new{m.Id,m.InitiativeId,m.UserId,m.Role,m.State,m.JoinedAt,m.RetiredAt,m.SourceRequestId}).ToArrayAsync(),
                membershipEvents=await db.MembershipEvents.AsNoTracking().Where(e=>own.Contains(e.Membership.InitiativeId)).Select(e=>new{e.Id,e.Membership.InitiativeId,e.Membership.UserId,e.MembershipId,e.ActorId,e.RequestId,e.Type,e.OccurredAt}).ToArrayAsync(),
                requests=await db.ParticipationRequests.AsNoTracking().Where(q=>own.Contains(q.InitiativeId)).Select(q=>new{q.Id,q.InitiativeId,q.ApplicantId,q.OfferedSkillId,q.Message,q.Role,q.Availability,q.State,q.DecisionComment,q.CreatedAt,q.UpdatedAt,q.DecidedAt}).ToArrayAsync(),
                projects=await db.Projects.AsNoTracking().Where(p=>own.Contains(p.SourceInitiativeId)).Select(p=>new{p.Id,p.SourceInitiativeId,p.Name,p.Description,p.Objective,p.State,p.StartDate,p.EstimatedEndDate,p.RepositoryUrl,p.CreatedAt,p.UpdatedAt}).ToArrayAsync()};
            return JsonSerializer.SerializeToNode(data,JsonOptions())!;
        }
        async Task<Response> Send(string method,string path,string? actor,int status,string? code=null,string? body=null,string contentType="application/json",bool export=true)
        {
            var result=await Raw(method,path,actor,body,contentType);count++;
            Check(result.Status==status,$"HTTP {status} {method} {path}; observado {result.Status}");
            if(status==204)Check(result.Raw.Length==0,"204 sin cuerpo ni envoltorio.");
            if(code is not null)Check(result.Body!["error"]!["code"]!.GetValue<string>()==code,"Código "+code);
            if(status>=400)Check(result.Body!["error"]!["fields"] is JsonObject,"fields siempre objeto.");
            if(export)cases.Add(new{method,path,actor,input=body,contentType,status,body=result.Body,location=result.Location,moment=clock.Value});
            return result;
        }
        async Task<Response> Raw(string method,string path,string? actor,string? body=null,string contentType="application/json")
        {
            using var request=new HttpRequestMessage(new HttpMethod(method),path);
            if(actor is not null)request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",tokens[actor]);
            if(body is not null)request.Content=new StringContent(body,System.Text.Encoding.UTF8,contentType);
            using var response=await client!.SendAsync(request);var raw=await response.Content.ReadAsStringAsync();
            return new((int)response.StatusCode,raw.Length==0?null:JsonNode.Parse(raw),raw,response.Headers.Location?.ToString());
        }
        async Task Sql(string command){await using var sql=new SqlConnection(connection);await sql.OpenAsync();await using var statement=new SqlCommand(command,sql);await statement.ExecuteNonQueryAsync();}
    }
    private static JsonSerializerOptions JsonOptions()=>new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
    private static JsonObject Body()=>new(){["title"]="Edición concurrente EF09",["type"]="idea",["summary"]="Comprobar edición y archivo con revisión común.",["description"]="La edición debe competir por la misma revisión del archivo.",["problem"]="Evitar cambios perdidos entre operaciones concurrentes.",["beneficiaries"]="Comunidad universitaria",["categoryId"]="education",["skillIds"]=new JsonArray("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2"),["estimatedMembers"]=4,["visibility"]="public",["tags"]=new JsonArray("ef09")};
    private sealed record Response(int Status,JsonNode? Body,string Raw,string? Location);
    private static void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
