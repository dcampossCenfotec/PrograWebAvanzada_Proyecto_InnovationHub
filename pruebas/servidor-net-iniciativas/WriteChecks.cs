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

internal static class WriteChecks
{
    internal static async Task RunAsync(string connection,IConfiguration config,string[] args)
    {
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(db.Database.GetMigrations()),"Migraciones completas antes de escribir.");
        Require(await db.Users.CountAsync()==5&&await db.Initiatives.CountAsync()==8&&await db.Sessions.CountAsync()==0&&!await db.Users.AnyAsync(u=>u.PasswordHash!=null),"Test seed limpio; no borrar actividad ajena.");
        var original=await UpgradeAudit.Fingerprint(connection);
        var owner=Guid.Parse("11111111-1111-4111-8111-111111111111");var outsider=Guid.Parse("33333333-3333-4333-8333-333333333333");
        var prefix="EF08 "+Guid.NewGuid().ToString("N")[..10];
        var now=DateTimeOffset.UtcNow;now=new DateTimeOffset(now.Ticks-now.Ticks%TimeSpan.TicksPerMillisecond,TimeSpan.Zero);
        var clock=new WriteClock(now);var barrier=new WriteConcurrency();var trace=new SqlTrace();
        var tokens=new Dictionary<string,string>();var sessionIds=new List<Guid>();var ids=new List<Guid>();var cases=new List<WriteCase>();
        var changedSeeds=new List<SeedSnapshot>();WebApplication? host=null;HttpClient? http=null;var count=0;
        try
        {
            var protector=new SessionTokenProtector(config);
            foreach(var (actor,userId) in new[]{("owner",owner),("outsider",outsider)})
            {
                var token=protector.Create();tokens[actor]=token;var id=Guid.NewGuid();sessionIds.Add(id);
                db.Sessions.Add(new Session {Id=id,UserId=userId,TokenHash=protector.Hash(token),CreatedAt=now,ExpiresAt=now.AddDays(1)});
            }
            await db.SaveChangesAsync();db.ChangeTracker.Clear();host=await StartHost();
            http=new HttpClient {BaseAddress=new Uri(host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single())};
            var create=await Send("POST","",Body(prefix+" creación"),"owner",201);var first=Id(create);ids.Add(first);
            var aggregate=await db.Initiatives.AsNoTracking().Include(i=>i.InitiativeSkills).Include(i=>i.Tags).AsSplitQuery().SingleAsync(i=>i.Id==first);
            var membership=await db.Memberships.AsNoTracking().SingleAsync(m=>m.InitiativeId==first);
            var joined=await db.MembershipEvents.AsNoTracking().SingleAsync(e=>e.MembershipId==membership.Id);
            Require(aggregate.OwnerId==owner&&aggregate.State=="published"&&aggregate.Revision==0&&membership.UserId==owner&&membership.State=="active"
                &&membership.Role=="Propietario"&&membership.SourceRequestId==null&&membership.RetiredAt==null
                &&joined.Type=="joined"&&joined.ActorId==owner&&joined.RequestId==null&&joined.OccurredAt==aggregate.CreatedAt,"POST guarda iniciativa, periodo y evento inicial coherentes.");
            Require(aggregate.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>s.SkillId.ToString()).SequenceEqual(Body()["skillIds"]!.AsArray().Select(n=>n!.GetValue<string>()))
                &&aggregate.Tags.OrderBy(t=>t.Position).Select(t=>t.Value).SequenceEqual(new[]{"Árbol","comunidad"}),"Orden de competencias y etiquetas persistido.");
            Require(create["data"]!["memberCount"]!.GetValue<int>()==1&&create["data"]!["availableSpaces"]!.GetValue<int>()==3,"Representación POST cuenta propietario y espacios.");
            await CheckDerived(first);var oldCreated=aggregate.CreatedAt;var oldMembership=membership.Id;
            clock.Value=clock.Value.AddSeconds(1);
            var edit=Body(prefix+" edición");edit["skillIds"]=new JsonArray("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa8","aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2");edit["tags"]=new JsonArray("otra","Árbol");edit["visibility"]="private";
            await Send("PUT","/"+first,edit,"owner",200);
            var updated=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==first);
            Require(updated.CreatedAt==oldCreated&&updated.OwnerId==owner&&updated.State=="published"&&updated.Revision==1&&updated.UpdatedAt==clock.Value,"PUT conserva inmutables y guarda fecha/revisión.");
            Require((await db.Memberships.AsNoTracking().SingleAsync(m=>m.InitiativeId==first)).Id==oldMembership&&await db.MembershipEvents.CountAsync(e=>e.MembershipId==oldMembership)==1,"PUT no duplica periodo ni evento.");
            Require((await db.InitiativeSkills.Where(s=>s.InitiativeId==first).OrderBy(s=>s.Position).Select(s=>s.SkillId).ToArrayAsync()).SequenceEqual(edit["skillIds"]!.AsArray().Select(n=>Guid.Parse(n!.GetValue<string>())))
                &&(await db.InitiativeTags.Where(t=>t.InitiativeId==first).OrderBy(t=>t.Position).Select(t=>t.Value).ToArrayAsync()).SequenceEqual(new[]{"otra","Árbol"}),"PUT reemplaza listas, admite reordenar y elimina valores antiguos.");
            await CheckDerived(first);
            var found=await Send("GET","?q="+Uri.EscapeDataString(prefix+" edición"),null,"owner",200);
            Require(found["pagination"]!["total"]!.GetValue<int>()==1,"Búsqueda refleja edición sin backfill posterior.");
            await Send("GET","/"+first,null,"outsider",404);
            await Send("PUT","/"+first,Body(),"outsider",403);
            await Send("PUT","/"+Guid.NewGuid(),Body(),"owner",404);
            await Send("PUT","/invalido",Body(),"owner",400,"VALIDATION_ERROR");
            await Send("POST","",Body(),null,401);await Send("PUT","/"+first,Body(),null,401);
            await Send("POST","",new JsonObject(),"owner",400,"VALIDATION_ERROR");
            await Send("POST","",new JsonArray(),"owner",400,"VALIDATION_ERROR");
            foreach(var (field,value) in Invalids())
            {
                var body=Body();body[field]=value?.DeepClone();var before=await UpgradeAudit.Fingerprint(connection);
                var failed=await Send("POST","",body,"owner",400,"VALIDATION_ERROR");
                Require(failed["error"]!["fields"]![field] is not null,"Validación señala campo: "+field);
                Require(before==await UpgradeAudit.Fingerprint(connection),"Entrada inválida no escribe filas.");
            }
            var missing=Body();missing.Remove("tags");await Send("POST","",missing,"owner",400,"VALIDATION_ERROR");
            foreach(var field in new[]{"id","ownerId","state","createdAt","updatedAt","revision","memberCount","availableSpaces","access","titleNormalized","titleSortKey","searchText","publicSearchText"})
            {
                var body=Body();body[field]="inyectado";await Send("POST","",body,"owner",400,"VALIDATION_ERROR");await Send("PUT","/"+first,body,"owner",400,"VALIDATION_ERROR");
            }
            var invalidCatalog=Body();invalidCatalog["categoryId"]="no-existe";invalidCatalog["skillIds"]=new JsonArray(Guid.NewGuid().ToString());
            var invalidResult=await Send("POST","",invalidCatalog,"owner",400,"VALIDATION_ERROR");
            Require(invalidResult["error"]!["fields"]!["categoryId"] is not null&&invalidResult["error"]!["fields"]!["skillIds"] is not null,"Referencias inválidas acumulan errores antes de escribir.");
            await db.Skills.Where(s=>s.Id==Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2")).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.Active,false));
            try{await Send("POST","",Body(),"owner",400,"VALIDATION_ERROR",false);}finally{await db.Skills.Where(s=>s.Id==Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2")).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.Active,true));}
            await db.Categories.Where(c=>c.Id=="education").ExecuteUpdateAsync(c=>c.SetProperty(x=>x.Active,false));
            try{await Send("POST","",Body(),"owner",400,"VALIDATION_ERROR",false);}finally{await db.Categories.Where(c=>c.Id=="education").ExecuteUpdateAsync(c=>c.SetProperty(x=>x.Active,true));}
            // Cambiar solo datos desechables Test; guardar snapshots para restaurar el seed exacto.
            foreach(var (ending,state) in new[]{("008","converted"),("007","draft"),("005","archived")})
            {
                var seedId=Guid.Parse("10000000-0000-4000-8000-000000000"+ending);
                var seed=await db.Initiatives.AsNoTracking().Include(i=>i.InitiativeSkills).Include(i=>i.Tags).AsSplitQuery().SingleAsync(i=>i.Id==seedId);
                changedSeeds.Add(new(seed,seed.InitiativeSkills.ToArray(),seed.Tags.ToArray()));
                var body=FromSeed(seed);body["title"]=prefix+" "+state;
                if(state=="archived")await Send("PUT","/"+seedId,body,"owner",409,"STATE_CONFLICT");
                else
                {
                    await Send("PUT","/"+seedId,body,"owner",200);
                    Require((await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==seedId)).State==state,"PUT conserva estado "+state);
                    if(state=="converted")
                    {
                        var lower=(JsonObject)body.DeepClone();lower["estimatedMembers"]=1;await Send("PUT","/"+seedId,lower,"owner",400,"VALIDATION_ERROR");
                        Require(await db.Memberships.CountAsync(m=>m.InitiativeId==seedId&&m.State=="active")==3&&await db.Projects.CountAsync(p=>p.SourceInitiativeId==seedId)==1,"Edición conserva equipo y proyecto vinculado.");
                        body["estimatedMembers"]=4;await Send("PUT","/"+seedId,body,"owner",200);
                    }
                }
            }
            var minimum=Body("a2345");minimum["summary"]=new string('s',15);minimum["description"]=new string('d',20);minimum["problem"]=new string('p',10);minimum["beneficiaries"]="abc";minimum["estimatedMembers"]=1;minimum["skillIds"]=new JsonArray("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2");minimum["tags"]=new JsonArray();
            ids.Add(Id(await Send("POST","",minimum,"owner",201)));
            var maximum=Body(new string('t',100));maximum["summary"]=new string('s',240);maximum["description"]=new string('d',2000);maximum["problem"]=new string('p',500);maximum["beneficiaries"]=new string('b',150);maximum["estimatedMembers"]=100;
            maximum["skillIds"]=new JsonArray((await db.Skills.AsNoTracking().OrderBy(s=>s.Id).Select(s=>s.Id.ToString()).ToArrayAsync()).Select(s=>(JsonNode?)JsonValue.Create(s)).ToArray());
            maximum["tags"]=new JsonArray(Enumerable.Range(0,10).Select(n=>(JsonNode?)JsonValue.Create(new string((char)('a'+n),40))).ToArray());
            ids.Add(Id(await Send("POST","",maximum,"owner",201)));
            var hangul=Body(prefix+" Unicode");hangul["tags"]=new JsonArray(new string('한',40));
            ids.Add(Id(await Send("POST","",hangul,"owner",201))); // NFD puede expandir una etiqueta válida.
            var emptyKey=Body(prefix+" diacrítico");emptyKey["tags"]=new JsonArray("\u0301");ids.Add(Id(await Send("POST","",emptyKey,"owner",201)));
            var padded=Body(prefix+" claves distintas");padded["tags"]=new JsonArray("a","a \u0301");ids.Add(Id(await Send("POST","",padded,"owner",201)));
            var bom=Body("\uFEFF"+prefix+" BOM\uFEFF");var bomResponse=await Send("POST","",bom,"owner",201);
            Require(bomResponse["data"]!["title"]!.GetValue<string>()==prefix+" BOM","Trim elimina BOM como Express.");
            var nextLine=Body("\u0085"+prefix+" NEL\u0085");var nextResponse=await Send("POST","",nextLine,"owner",201);
            Require(nextResponse["data"]!["title"]!.GetValue<string>().StartsWith('\u0085'),"Trim conserva NEXT LINE como Express.");
            var decimalInteger=Body(prefix+" decimal entero");decimalInteger["estimatedMembers"]=JsonNode.Parse("4.0");ids.Add(Id(await Send("POST","",decimalInteger,"owner",201)));
            var rollbackBefore=await UpgradeAudit.Fingerprint(connection);
            await Sql("ALTER TABLE MembershipEvents WITH NOCHECK ADD CONSTRAINT CK_EF08_CreateRollback CHECK (ActorId <> '11111111-1111-4111-8111-111111111111')");
            try{await Send("POST","",Body(prefix+" rollback"),"owner",500,"INTERNAL_ERROR",false);}finally{await Sql("ALTER TABLE MembershipEvents DROP CONSTRAINT CK_EF08_CreateRollback");}
            Require(rollbackBefore==await UpgradeAudit.Fingerprint(connection),"Fallo SQL del evento revierte creación completa.");
            var rollbackEdit=Body(prefix+" rollback edición");rollbackEdit["tags"]=new JsonArray("EF08_RECHAZAR");
            await Sql("ALTER TABLE InitiativeTags WITH NOCHECK ADD CONSTRAINT CK_EF08_UpdateRollback CHECK (Value <> N'EF08_RECHAZAR')");
            try{await Send("PUT","/"+first,rollbackEdit,"owner",500,"INTERNAL_ERROR",false);}finally{await Sql("ALTER TABLE InitiativeTags DROP CONSTRAINT CK_EF08_UpdateRollback");}
            Require(rollbackBefore==await UpgradeAudit.Fingerprint(connection),"Fallo SQL al reinsertar etiquetas revierte escalares, revisión y ambas listas.");
            barrier.Arm();var a=Body(prefix+" carrera A");var b=Body(prefix+" carrera B");
            var responses=await Task.WhenAll(RawSend("PUT","/"+first,a,"owner"),RawSend("PUT","/"+first,b,"owner"));barrier.Disarm();
            count+=2;Require(responses.Count(x=>x.Status==200)==1&&responses.Count(x=>x.Status==409)==1,"Dos PUT con misma revisión: un ganador 200 y un conflicto 409.");
            Require(responses.Single(x=>x.Status==409).Body["error"]!["code"]!.GetValue<string>()=="CONCURRENT_MODIFICATION","Conflicto devuelve código contractual.");
            var winner=responses.Single(x=>x.Status==200).Body["data"]!["title"]!.GetValue<string>();
            Require((await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==first)).Title==winner,"SQL conserva exactamente al ganador; no mezcla escrituras.");await CheckDerived(first);
            if(args.SingleOrDefault(a=>a.StartsWith("--write-export="))?[15..] is {} export)
                await File.WriteAllTextAsync(export,JsonSerializer.Serialize(new {cases},new JsonSerializerOptions {PropertyNamingPolicy=JsonNamingPolicy.CamelCase}));
            if(args.SingleOrDefault(a=>a.StartsWith("--write-sql="))?[12..] is {} sqlPath)
                await File.WriteAllTextAsync(sqlPath,string.Join("\n\n",trace.Commands.Where(s=>s.Contains("UPDATE [Initiatives]",StringComparison.Ordinal)||s.Contains("INSERT INTO [Initiatives]",StringComparison.Ordinal)).Take(3)));
            Console.WriteLine($"OK EF08 HTTP/SQL: {count} respuestas verificadas; creación/edición, validación, límites, rollback real y revisión concurrente.");
        }
        finally
        {
            barrier.Disarm();http?.Dispose();if(host is not null)await host.DisposeAsync();db.ChangeTracker.Clear();
            await db.MembershipEvents.Where(e=>db.Memberships.Where(m=>ids.Contains(m.InitiativeId)).Select(m=>m.Id).Contains(e.MembershipId)).ExecuteDeleteAsync();
            await db.Memberships.Where(m=>ids.Contains(m.InitiativeId)).ExecuteDeleteAsync();await db.Initiatives.Where(i=>ids.Contains(i.Id)).ExecuteDeleteAsync();
            foreach(var snapshot in changedSeeds)
            {
                await db.InitiativeSkills.Where(s=>s.InitiativeId==snapshot.Entry.Id).ExecuteDeleteAsync();await db.InitiativeTags.Where(t=>t.InitiativeId==snapshot.Entry.Id).ExecuteDeleteAsync();
                var current=await db.Initiatives.SingleAsync(i=>i.Id==snapshot.Entry.Id);
                db.Entry(current).CurrentValues.SetValues(snapshot.Entry);
                foreach(var item in snapshot.Skills){item.Initiative=current;db.InitiativeSkills.Add(item);}
                foreach(var item in snapshot.Tags){item.Initiative=current;db.InitiativeTags.Add(item);}
                await db.SaveChangesAsync();db.ChangeTracker.Clear();
            }
            await db.Sessions.Where(s=>sessionIds.Contains(s.Id)).ExecuteDeleteAsync();
            Require(original==await UpgradeAudit.Fingerprint(connection),"Limpieza exacta deja las 14 tablas originales idénticas, sin sesiones ni datos efímeros.");
        }
        JsonObject Body(string? title=null)=>new(){["title"]="  "+(title??prefix+" válida")+"  ",["type"]="idea",["summary"]="Resumen de iniciativa para pruebas reales.",
            ["description"]="Descripción detallada de una iniciativa de prueba real.",["problem"]="Problema concreto que atiende la iniciativa.",["beneficiaries"]="Comunidad universitaria",
            ["categoryId"]="education",["skillIds"]=new JsonArray("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2","aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa8"),["estimatedMembers"]=4,["visibility"]="public",["tags"]=new JsonArray("Árbol","comunidad")};
        JsonObject FromSeed(Initiative seed)=>new(){["title"]=seed.Title,["type"]=seed.Type,["summary"]=seed.Summary,["description"]=seed.Description,["problem"]=seed.Problem,["beneficiaries"]=seed.Beneficiaries,["categoryId"]=seed.CategoryId,
            ["skillIds"]=new JsonArray(seed.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>(JsonNode?)JsonValue.Create(s.SkillId.ToString())).ToArray()),["estimatedMembers"]=seed.EstimatedMembers,["visibility"]=seed.Visibility,
            ["tags"]=new JsonArray(seed.Tags.OrderBy(t=>t.Position).Select(t=>(JsonNode?)JsonValue.Create(t.Value)).ToArray())};
        IEnumerable<(string,JsonNode?)> Invalids()
        {
            foreach(var field in new[]{"title","summary","description","problem","beneficiaries"}){yield return(field,null);yield return(field,JsonValue.Create(42));yield return(field,JsonValue.Create(" "));}
            foreach(var (field,length) in new[]{("title",101),("summary",241),("description",2001),("problem",501),("beneficiaries",151)})yield return(field,JsonValue.Create(new string('x',length)));
            foreach(var value in new[]{"otro","IDEA"})yield return("type",JsonValue.Create(value));
            yield return("categoryId",JsonValue.Create("Bad_ID"));yield return("visibility",JsonValue.Create("otra"));
            foreach(var value in new JsonNode?[]{null,JsonValue.Create("4"),JsonValue.Create(0),JsonValue.Create(101),JsonValue.Create(2.5)})yield return("estimatedMembers",value);
            foreach(var value in new JsonNode?[]{null,JsonValue.Create("x"),new JsonArray(),new JsonArray("mal"),new JsonArray("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa2","AAAAAAAA-AAAA-4AAA-8AAA-AAAAAAAAAAA2"),new JsonArray(Enumerable.Range(0,11).Select(_=>(JsonNode?)JsonValue.Create(Guid.NewGuid().ToString())).ToArray())})yield return("skillIds",value);
            foreach(var value in new JsonNode?[]{null,JsonValue.Create("x"),new JsonArray(" "),new JsonArray(1),new JsonArray(new string('x',41)),new JsonArray("Árbol","arbol"),new JsonArray(Enumerable.Range(0,11).Select(n=>(JsonNode?)JsonValue.Create("tag"+n)).ToArray())})yield return("tags",value);
        }
        async Task CheckDerived(Guid id)
        {
            var entry=await db.Initiatives.AsNoTracking().Include(i=>i.Tags).SingleAsync(i=>i.Id==id);var before=(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText);var key=entry.TitleSortKey;
            InitiativeSearch.Apply(entry,entry.Tags.OrderBy(t=>t.Position).Select(t=>t.Value));
            Require(before==(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText)&&key is not null&&key.SequenceEqual(entry.TitleSortKey!),"Cuatro derivados correctos en la misma escritura, sin backfill.");
        }
        async Task<JsonObject> Send(string method,string suffix,JsonNode? input,string? actor,int expected,string? code=null,bool export=true)
        {
            var response=await RawSend(method,suffix,input,actor);count++;
            if(method=="POST"&&response.Status==201)ids.Add(Id(response.Body));
            Require(response.Status==expected,$"HTTP {expected}: {method} {suffix} / {actor??"visitor"}; observado={response.Status}");
            if(code is not null)Require(response.Body["error"]!["code"]!.GetValue<string>()==code,"Código "+code);
            if(expected>=400)Require(response.Body["error"]!["fields"] is JsonObject,"Error mantiene fields objeto.");
            if(export)
            {
                Guid[]? created=null;
                if(method=="POST"&&expected==201)
                {
                    var id=Id(response.Body);var m=await db.Memberships.SingleAsync(m=>m.InitiativeId==id);var e=await db.MembershipEvents.SingleAsync(e=>e.MembershipId==m.Id);db.ChangeTracker.Clear();
                    created=[id,m.Id,e.Id];
                }
                cases.Add(new(method,"/api/initiatives"+suffix,actor,input?.DeepClone(),expected,response.Location,response.Body.DeepClone(),clock.Value,created));
            }
            return response.Body;
        }
        async Task<(int Status,JsonObject Body,string? Location)> RawSend(string method,string suffix,JsonNode? input,string? actor)
        {
            using var request=new HttpRequestMessage(new HttpMethod(method),"/api/initiatives"+suffix);
            if(actor is not null)request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",tokens[actor]);
            if(input is not null)request.Content=new StringContent(input.ToJsonString(),System.Text.Encoding.UTF8,"application/json");
            using var response=await http!.SendAsync(request);var raw=await response.Content.ReadAsStringAsync();
            var json=JsonNode.Parse(raw)!.AsObject();var data=json["data"]?.ToJsonString()??"";
            foreach(var name in new[]{"revision","searchText","publicSearchText","titleNormalized","titleSortKey","passwordHash","tokenHash","email"})Require(!data.Contains("\""+name+"\"",StringComparison.Ordinal),"Sin campo interno "+name);
            return ((int)response.StatusCode,json,response.Headers.Location?.ToString());
        }
        async Task Sql(string text){await using var sql=new SqlConnection(connection);await sql.OpenAsync();await using var command=new SqlCommand(text,sql);await command.ExecuteNonQueryAsync();}
        async Task<WebApplication> StartHost()
        {
            var root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../servidor-net"));
            var builder=WebApplication.CreateBuilder(new WebApplicationOptions {ContentRootPath=root,EnvironmentName="Development",ApplicationName=typeof(InitiativesController).Assembly.GetName().Name});
            builder.Configuration.AddConfiguration(config);builder.Logging.ClearProviders();builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddDbContext<InnovationHubContext>(o=>o.UseSqlServer(connection).AddInterceptors(barrier,trace));builder.Services.AddContractApi(builder.Configuration);builder.Services.AddSingleton<TimeProvider>(clock);
            var app=builder.Build();app.UseContractApi();app.MapControllers();await app.StartAsync();return app;
        }
    }
    private static Guid Id(JsonObject response)=>Guid.Parse(response["data"]!["id"]!.GetValue<string>());
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);if(!label.StartsWith("Sin campo interno")&&!label.StartsWith("Tabla original"))Console.WriteLine("PASS "+label);}
    private sealed record SeedSnapshot(Initiative Entry,InitiativeSkill[] Skills,InitiativeTag[] Tags);
    private sealed record WriteCase(string Method,string Path,string? Actor,JsonNode? Input,int Status,string? Location,JsonNode Body,DateTimeOffset Moment,Guid[]? CreatedIds);
}
