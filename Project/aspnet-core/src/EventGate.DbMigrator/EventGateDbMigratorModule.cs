using EventGate.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace EventGate.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(EventGateEntityFrameworkCoreModule),
    typeof(EventGateApplicationContractsModule)
    )]
public class EventGateDbMigratorModule : AbpModule
{
}
