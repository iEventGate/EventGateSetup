using Microsoft.Extensions.Localization;
using EventGate.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace EventGate;

[Dependency(ReplaceServices = true)]
public class EventGateBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<EventGateResource> _localizer;

    public EventGateBrandingProvider(IStringLocalizer<EventGateResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
