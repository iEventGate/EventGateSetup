using Volo.Abp.Modularity;

namespace EventGate;

public abstract class EventGateApplicationTestBase<TStartupModule> : EventGateTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
