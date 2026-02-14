using EventGate.Samples;
using Xunit;

namespace EventGate.EntityFrameworkCore.Applications;

[Collection(EventGateTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<EventGateEntityFrameworkCoreTestModule>
{

}
