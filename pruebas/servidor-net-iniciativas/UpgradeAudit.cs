using System.Security.Cryptography;
using System.Text;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

internal static class UpgradeAudit
{
    private static readonly Dictionary<string,string> Tables=new()
    {
        ["Categories"]="Id",["Skills"]="Id",["Users"]="Id",["Sessions"]="Id",
        ["UserSkills"]="UserId,SkillId",["UserInterests"]="UserId,Position",
        ["Initiatives"]="Id",["InitiativeSkills"]="InitiativeId,SkillId",["InitiativeTags"]="InitiativeId,Position",
        ["ParticipationRequests"]="Id",["Memberships"]="Id",["MembershipEvents"]="Id",["Projects"]="Id",["ProjectTechnologies"]="ProjectId,Position"
    };
    internal static async Task RunAsync(string[] args)
    {
        var profile=args.Single(a=>a.StartsWith("--verify-upgrade="))[17..];
        var target=profile switch {"baseline"=>"InnovationHub_Final_Baseline","demo"=>"InnovationHub_Final_Dev",_=>throw new InvalidOperationException("Solo baseline o demo.")};
        if(!args.Contains("--confirm="+target))throw new InvalidOperationException("Confirma el destino exacto.");
        var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
        var builder=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
        if(builder.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or "InnovationHub_Final_Dev" or "InnovationHub_Final_Baseline" or "InnovationHub_Final_Test"))throw new InvalidOperationException("Destino privado desconocido.");
        builder.InitialCatalog=target;var connection=builder.ConnectionString;
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        var expected=db.Database.GetMigrations().ToArray();var applied=(await db.Database.GetAppliedMigrationsAsync()).ToArray();
        Require(expected.Length==5&&applied.Length is 2 or 3 or 4 or 5&&expected.Take(applied.Length).SequenceEqual(applied),"Historial conocido antes de actualizar.");
        var before=await Fingerprint(connection);Console.WriteLine("ORIGINAL_DATA_BEFORE "+target+" "+before);
        await db.Database.MigrateAsync();var filled=await InitiativeSearchBackfill.RunAsync(db);
        Require((await db.Database.GetAppliedMigrationsAsync()).SequenceEqual(expected),"Cinco migraciones aplicadas, sin alterar las anteriores.");
        var after=await Fingerprint(connection);Require(before==after,"Todos los datos originales de las 14 tablas conservados; solo campos derivados/historial nuevo cambian.");
        Require(!await db.Initiatives.AnyAsync(i=>i.TitleNormalized==null||i.PublicSearchText==null||i.SearchText==null||i.TitleSortKey==null),"Ninguna iniciativa sin índice derivado.");
        var entries=await db.Initiatives.AsNoTracking().Include(i=>i.Tags).AsSplitQuery().ToListAsync();
        foreach(var entry in entries)
        {
            var old=(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText);
            var previousKey=entry.TitleSortKey;
            InitiativeSearch.Apply(entry,entry.Tags.OrderBy(t=>t.Position).Select(t=>t.Value));
            Require(old==(entry.TitleNormalized,entry.PublicSearchText,entry.SearchText)&&previousKey is not null&&previousKey.AsSpan().SequenceEqual(entry.TitleSortKey),"Índice derivado corresponde a textos y etiquetas actuales.");
        }
        Require(await InitiativeSearchBackfill.RunAsync(db)==0,"Backfill idempotente.");
        Require(before==await Fingerprint(connection),"Repetición no cambia ningún dato original.");
        Console.WriteLine($"OK EF07 UPGRADE {target}; filas rellenadas={filled}; ORIGINAL_DATA_AFTER {after}");
    }
    internal static async Task<string> Fingerprint(string connection)
    {
        await using var sql=new SqlConnection(connection);await sql.OpenAsync();using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var (table,order) in Tables)
        {
            var columns=new List<string>();
            await using(var metadata=new SqlCommand("SELECT name FROM sys.columns WHERE object_id=OBJECT_ID(@table) ORDER BY column_id",sql))
            {
                metadata.Parameters.AddWithValue("@table","dbo."+table);await using var reader=await metadata.ExecuteReaderAsync();
                while(await reader.ReadAsync())
                {
                    var name=reader.GetString(0);
                    if(table=="Initiatives"&&name is ("TitleNormalized" or "PublicSearchText" or "SearchText" or "TitleSortKey"))continue;
                    columns.Add("["+name.Replace("]","]]",StringComparison.Ordinal)+"]");
                }
            }
            Require(columns.Count>0,"Tabla original disponible: "+table);
            var ordering=string.Join(",",order.Split(',').Select(n=>"["+n+"]"));
            await using var command=new SqlCommand("SELECT "+string.Join(",",columns)+" FROM [dbo].["+table+"] ORDER BY "+ordering+" FOR JSON PATH,INCLUDE_NULL_VALUES",sql);
            await using var rows=await command.ExecuteReaderAsync();hash.AppendData(Encoding.UTF8.GetBytes(table+"\n"));
            while(await rows.ReadAsync())hash.AppendData(Encoding.UTF8.GetBytes(rows.GetString(0)));
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
