using System.Collections.Concurrent;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

internal sealed class SqlTrace:DbCommandInterceptor
{
    internal ConcurrentQueue<string> Commands {get;}=new();
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
        CommandEventData eventData,InterceptionResult<DbDataReader> result,CancellationToken cancellationToken=default)
    { Commands.Enqueue(command.CommandText);return ValueTask.FromResult(result); }
}
