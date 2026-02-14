using Volo.Abp.Modularity;

namespace EventGate;

/* Inherit from this class for your domain layer tests. */
public abstract class EventGateDomainTestBase<TStartupModule> : EventGateTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
