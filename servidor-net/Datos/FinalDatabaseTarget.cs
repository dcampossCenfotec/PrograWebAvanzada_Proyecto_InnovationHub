using Microsoft.Data.SqlClient;

namespace InnovationHub.ServidorNet.Datos;

// Selección explícita en memoria: conserva servidor/credenciales y el secreto histórico.
internal static class FinalDatabaseTarget
{
    internal const string Demo = "InnovationHub_Final_Dev";
    internal const string Baseline = "InnovationHub_Final_Baseline";
    internal const string Test = "InnovationHub_Final_Test";

    internal static string Select(string? connectionString, string profile, bool development)
    {
        if (!development)
            throw new InvalidOperationException("Los perfiles finales locales requieren Development.");
        var target = profile switch
        {
            "demo" => Demo, "baseline" => Baseline, "test" => Test,
            _ => throw new InvalidOperationException("Perfil final inválido: usar demo, baseline o test.")
        };
        var builder = new SqlConnectionStringBuilder(connectionString);
        if (builder.InitialCatalog is not ("InnovationHub_Tarea3_Dev" or "InnovationHub_Tarea3_Test"
            or Demo or Baseline or Test))
            throw new InvalidOperationException("La conexión privada debe identificar una base exclusiva de InnovationHub.");
        builder.InitialCatalog = target;
        return builder.ConnectionString;
    }

    internal static void Require(string name)
    {
        if (name is not (Demo or Baseline or Test))
            throw new InvalidOperationException("La operación final rechaza bases históricas y destinos ajenos.");
    }
}
