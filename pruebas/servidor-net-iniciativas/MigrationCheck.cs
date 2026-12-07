using System.Data;
using InnovationHub.ServidorNet.Datos;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

internal static class MigrationCheck
{
    internal static async Task RunAsync(string connection)
    {
        await using var db=new InnovationHubContext(new DbContextOptionsBuilder<InnovationHubContext>().UseSqlServer(connection).Options);
        var migrations=db.Database.GetMigrations().ToArray();var applied=(await db.Database.GetAppliedMigrationsAsync()).ToArray();
        Require(migrations.Length==5&&applied.Length is 2 or 3 or 4 or 5&&migrations.Take(applied.Length).SequenceEqual(applied),"Historial Test conocido.");
        Require(await Scalar(connection,"SELECT COUNT(*) FROM Users")==5&&await Scalar(connection,"SELECT COUNT(*) FROM Sessions")==0
            &&await Scalar(connection,"SELECT COUNT(*) FROM Initiatives")==8&&await Scalar(connection,"SELECT COUNT(*) FROM Users WHERE PasswordHash IS NOT NULL")==0,"Test limpio; no borrar actividad ajena.");
        var id=Guid.NewGuid();var seed=Guid.Parse("10000000-0000-4000-8000-000000000001");
        if(applied.Length>2)await db.GetService<IMigrator>().MigrateAsync(migrations[1]);
        var originalTitle=await Text(connection,"SELECT Title FROM Initiatives WHERE Id='10000000-0000-4000-8000-000000000001'");
        try
        {
            await using(var sql=new SqlConnection(connection))
            {
                await sql.OpenAsync();
                await using var command=new SqlCommand("""
                    UPDATE Initiatives SET Title=N'Título editado Æ EF07' WHERE Id=@seed;
                    INSERT INTO Initiatives(Id,OwnerId,Title,Type,Summary,Description,Problem,Beneficiaries,CategoryId,EstimatedMembers,Visibility,State,Revision,CreatedAt,UpdatedAt)
                    VALUES(@id,@owner,N'Nueva iniciativa ø EF07','idea',N'Resumen temporal para comprobar migración.',N'Descripción temporal que debe conservarse sin cambios.',N'Problema temporal para la prueba.',N'Comunidad temporal','education',2,'public','published',7,'2026-11-01T00:00:00+00:00','2026-11-02T00:00:00+00:00');
                    INSERT INTO InitiativeTags(InitiativeId,Position,Value,NormalizedValue) VALUES(@id,0,N'Árbol único',N'árbol único');
                    """,sql);
                command.Parameters.AddWithValue("@seed",seed);command.Parameters.AddWithValue("@id",id);command.Parameters.AddWithValue("@owner",Guid.Parse("11111111-1111-4111-8111-111111111111"));
                await command.ExecuteNonQueryAsync();
            }
            var before=await Snapshot(connection);
            await db.Database.MigrateAsync();
            Require(await InitiativeSearchBackfill.RunAsync(db)==2,"Backfill corrige seed editado y fila no seed con sus datos actuales.");
            Require(await Snapshot(connection)==before,"Migración/backfill conservan campos originales, Revision, fechas y relaciones.");
            var added=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==id);
            Require(added.TitleNormalized=="nueva iniciativa ø ef07"&&added.SearchText!.EndsWith("arbol unico",StringComparison.Ordinal),"Campos derivados respetan acentos y letras distintas.");
            var edited=await db.Initiatives.AsNoTracking().SingleAsync(i=>i.Id==seed);
            Require(edited.TitleNormalized=="titulo editado æ ef07","Seed editado no conserva índice de su título antiguo.");
            Require(await InitiativeSearchBackfill.RunAsync(db)==0,"Backfill repetido no cambia filas.");
            await db.Database.MigrateAsync();Require(await Snapshot(connection)==before,"Migración repetida conserva datos originales.");
            Console.WriteLine("OK EF07 MIGRACIÓN: actualización desde dos migraciones, backfill no seed/seed editado e idempotencia.");
        }
        finally
        {
            await using var sql=new SqlConnection(connection);await sql.OpenAsync();
            await using var cleanup=new SqlCommand("DELETE InitiativeTags WHERE InitiativeId=@id;DELETE Initiatives WHERE Id=@id;UPDATE Initiatives SET Title=@title,TitleNormalized=NULL,PublicSearchText=NULL,SearchText=NULL WHERE Id=@seed;",sql);
            cleanup.Parameters.AddWithValue("@id",id);cleanup.Parameters.AddWithValue("@seed",seed);cleanup.Parameters.AddWithValue("@title",originalTitle);
            await cleanup.ExecuteNonQueryAsync();db.ChangeTracker.Clear();await InitiativeSearchBackfill.RunAsync(db);
            Require(await db.Initiatives.CountAsync()==8&&await db.Sessions.CountAsync()==0,"Fixture de migración retirada; seed restaurado con cinco migraciones.");
        }
    }
    private static async Task<long> Scalar(string connection,string query)
    {await using var sql=new SqlConnection(connection);await sql.OpenAsync();await using var command=new SqlCommand(query,sql);return Convert.ToInt64(await command.ExecuteScalarAsync());}
    private static async Task<string> Text(string connection,string query)
    {await using var sql=new SqlConnection(connection);await sql.OpenAsync();await using var command=new SqlCommand(query,sql);return (string)(await command.ExecuteScalarAsync()??throw new InvalidOperationException("Falta texto."));}
    private static async Task<string> Snapshot(string connection)
    {
        await using var sql=new SqlConnection(connection);await sql.OpenAsync();
        await using var command=new SqlCommand("""
            SELECT Id,OwnerId,Title,Type,Summary,Description,Problem,Beneficiaries,CategoryId,EstimatedMembers,Visibility,State,Revision,CreatedAt,UpdatedAt
            FROM Initiatives ORDER BY Id FOR JSON PATH,INCLUDE_NULL_VALUES
            """,sql);
        await using var reader=await command.ExecuteReaderAsync();var text=new System.Text.StringBuilder();
        while(await reader.ReadAsync())text.Append(reader.GetString(0));
        return text.ToString();
    }
    private static void Require(bool value,string label){if(!value)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);}
}
