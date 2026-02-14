using EventGate.Samples;
using Xunit;

namespace EventGate.EntityFrameworkCore.Domains;

[Collection(EventGateTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<EventGateEntityFrameworkCoreTestModule>
{

}
