using Volo.Abp.Modularity;

namespace EventGate;

[DependsOn(
    typeof(EventGateDomainModule),
    typeof(EventGateTestBaseModule)
)]
public class EventGateDomainTestModule : AbpModule
{

}
