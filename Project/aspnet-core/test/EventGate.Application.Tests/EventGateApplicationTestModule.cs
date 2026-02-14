using Volo.Abp.Modularity;

namespace EventGate;

[DependsOn(
    typeof(EventGateApplicationModule),
    typeof(EventGateDomainTestModule)
)]
public class EventGateApplicationTestModule : AbpModule
{

}
