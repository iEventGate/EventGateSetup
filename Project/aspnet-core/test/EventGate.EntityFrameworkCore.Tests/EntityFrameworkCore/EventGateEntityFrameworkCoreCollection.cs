using Xunit;

namespace EventGate.EntityFrameworkCore;

[CollectionDefinition(EventGateTestConsts.CollectionDefinitionName)]
public class EventGateEntityFrameworkCoreCollection : ICollectionFixture<EventGateEntityFrameworkCoreFixture>
{

}
