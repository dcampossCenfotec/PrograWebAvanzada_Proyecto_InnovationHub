using System.Data;
using InnovationHub.ServidorNet.Servicios;
using Microsoft.EntityFrameworkCore;

namespace InnovationHub.ServidorNet.Datos;

public static class InitiativeSearchBackfill
{
    // Operación explícita tras MigrateAsync; no cambia textos, fechas, Revision ni relaciones.
    public static async Task<int> RunAsync(InnovationHubContext context,CancellationToken cancellationToken=default)
    {
        var count=0;var offset=0;
        await using var transaction=await context.Database.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        while(true)
        {
            var batch=await context.Initiatives.OrderBy(i=>i.Id).Skip(offset).Take(100).Include(i=>i.Tags).AsSplitQuery().ToListAsync(cancellationToken);
            if(batch.Count==0)break;
            foreach(var initiative in batch)
            {
                var previous=(initiative.TitleNormalized,initiative.PublicSearchText,initiative.SearchText);
                var previousKey=initiative.TitleSortKey;
                InitiativeSearch.Apply(initiative,initiative.Tags.OrderBy(t=>t.Position).Select(t=>t.Value));
                if(previous!=(initiative.TitleNormalized,initiative.PublicSearchText,initiative.SearchText)
                    ||previousKey is null||!previousKey.AsSpan().SequenceEqual(initiative.TitleSortKey))count++;
            }
            await context.SaveChangesAsync(cancellationToken);offset+=batch.Count;context.ChangeTracker.Clear();
        }
        await transaction.CommitAsync(cancellationToken);
        return count;
    }
}
