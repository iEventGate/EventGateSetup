using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace EventGate.Data;

/* This is used if database provider does't define
 * IEventGateDbSchemaMigrator implementation.
 */
public class NullEventGateDbSchemaMigrator : IEventGateDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
