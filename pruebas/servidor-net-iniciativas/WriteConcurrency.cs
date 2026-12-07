using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

// Barrera solo del host de pruebas: ambas transacciones leen la misma Revision
// antes de permitir su primer UPDATE. No modifica la API ni simula SQL.
internal sealed class WriteConcurrency:SaveChangesInterceptor
{
    private int waiting;private TaskCompletionSource? release;
    internal void Arm(){waiting=0;release=new(TaskCreationOptions.RunContinuationsAsynchronously);}
    internal void Disarm()=>release=null;
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,InterceptionResult<int> result,CancellationToken cancellationToken=default)
    {
        var barrier=release;
        if(barrier is not null&&eventData.Context!.ChangeTracker.Entries<Initiative>().Any(e=>e.State==EntityState.Modified))
        {
            if(Interlocked.Increment(ref waiting)==2)barrier.TrySetResult();
            await barrier.Task.WaitAsync(TimeSpan.FromSeconds(20),cancellationToken);
        }
        return result;
    }
}
internal sealed class WriteClock(DateTimeOffset value):TimeProvider
{
    internal DateTimeOffset Value {get;set;}=value;
    public override DateTimeOffset GetUtcNow()=>Value;
}
