using System.Threading.Tasks;

namespace EventGate.Data;

public interface IEventGateDbSchemaMigrator
{
    Task MigrateAsync();
}
