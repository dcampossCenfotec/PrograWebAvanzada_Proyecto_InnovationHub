using System.Text.Json;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

if(args.Contains("--normalize-lines"))
{
    var input=JsonSerializer.Deserialize<string[]>(await Console.In.ReadToEndAsync())??throw new InvalidOperationException("Entrada requerida.");
    Console.WriteLine(JsonSerializer.Serialize(input.Select(InitiativeSearch.Normalize)));return;
}
if(args.Any(a=>a.StartsWith("--removal-ui="))){await RemovalUiAudit.RunAsync(args);return;}
if(args.Any(a=>a.StartsWith("--write-ui="))){await WriteUiAudit.RunAsync(args);return;}
if(args.Any(a=>a.StartsWith("--ui-audit="))){await UiReadAudit.RunAsync(args);return;}
if(args.Any(a=>a.StartsWith("--verify-upgrade="))){await UpgradeAudit.RunAsync(args);return;}
const string target="InnovationHub_Final_Test";
if(!args.Contains("--confirm="+target))throw new InvalidOperationException("Confirma exclusivamente Final_Test.");
var config=new ConfigurationBuilder().AddUserSecrets("innovation-hub-servidor-net-tarea3").AddEnvironmentVariables().Build();
var connection=new SqlConnectionStringBuilder(config.GetConnectionString("InnovationHub"));
if(connection.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test" or "InnovationHub_Final_Dev" or "InnovationHub_Final_Baseline" or target))throw new InvalidOperationException("Destino privado desconocido.");
connection.InitialCatalog=target;
if(args.Contains("--verify-migration")){await MigrationCheck.RunAsync(connection.ConnectionString);return;}
if(args.Contains("--verify-writes")){await WriteChecks.RunAsync(connection.ConnectionString,config,args);return;}
if(args.Contains("--verify-removal")){await RemovalChecks.RunAsync(connection.ConnectionString,config,args);return;}
await ReadChecks.RunAsync(connection.ConnectionString,config,args);
