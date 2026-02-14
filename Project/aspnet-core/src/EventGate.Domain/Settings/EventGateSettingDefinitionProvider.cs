using Volo.Abp.Settings;

namespace EventGate.Settings;

public class EventGateSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(EventGateSettings.MySetting1));
    }
}
