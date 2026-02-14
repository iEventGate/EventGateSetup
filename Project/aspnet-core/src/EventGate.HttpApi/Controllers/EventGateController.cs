using EventGate.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace EventGate.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class EventGateController : AbpControllerBase
{
    protected EventGateController()
    {
        LocalizationResource = typeof(EventGateResource);
    }
}
