using InnovationHub.ServidorNet.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

internal sealed class RemovalGate:SaveChangesInterceptor
{
    private Guid target;private EntityState state;private int hits;
    internal TaskCompletionSource Entered {get;private set;}=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private TaskCompletionSource release=new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal void Arm(Guid id,EntityState match){target=id;state=match;hits=0;Entered=new(TaskCreationOptions.RunContinuationsAsynchronously);release=new(TaskCreationOptions.RunContinuationsAsynchronously);}
    internal void Release(){target=Guid.Empty;release.TrySetResult();}
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData data,InterceptionResult<int> result,CancellationToken ct=default)
    {
        if(target!=Guid.Empty&&data.Context!.ChangeTracker.Entries<Initiative>().Any(e=>e.Entity.Id==target&&e.State==state)&&Interlocked.Increment(ref hits)==1)
        {Entered.TrySetResult();await release.Task.WaitAsync(TimeSpan.FromSeconds(20),ct);}
        return result;
    }
}
