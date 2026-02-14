using System;
using System.Collections.Generic;
using System.Text;
using EventGate.Localization;
using Volo.Abp.Application.Services;

namespace EventGate;

/* Inherit your application services from this class.
 */
public abstract class EventGateAppService : ApplicationService
{
    protected EventGateAppService()
    {
        LocalizationResource = typeof(EventGateResource);
    }
}
