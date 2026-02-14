using EventGate.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace EventGate.Permissions;

public class EventGatePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var eventGateGroup = context.AddGroup(EventGatePermissions.GroupName, L("Permission:EventGate"));

        // Dashboard
        eventGateGroup.AddPermission(EventGatePermissions.Dashboard, L("Permission:Dashboard"));

        // Company Management
        var companyPermission = eventGateGroup.AddPermission(EventGatePermissions.Company.Default, L("Permission:Company"));
        companyPermission.AddChild(EventGatePermissions.Company.Create, L("Permission:Company.Create"));
        companyPermission.AddChild(EventGatePermissions.Company.Edit, L("Permission:Company.Edit"));
        companyPermission.AddChild(EventGatePermissions.Company.Delete, L("Permission:Company.Delete"));

        // Vendor Management
        var vendorPermission = eventGateGroup.AddPermission(EventGatePermissions.Vendor.Default, L("Permission:Vendor"));
        vendorPermission.AddChild(EventGatePermissions.Vendor.Create, L("Permission:Vendor.Create"));
        vendorPermission.AddChild(EventGatePermissions.Vendor.Edit, L("Permission:Vendor.Edit"));
        vendorPermission.AddChild(EventGatePermissions.Vendor.Delete, L("Permission:Vendor.Delete"));

        // Events
        var eventsPermission = eventGateGroup.AddPermission(EventGatePermissions.Events.Default, L("Permission:Events"));
        eventsPermission.AddChild(EventGatePermissions.Events.Create, L("Permission:Events.Create"));
        eventsPermission.AddChild(EventGatePermissions.Events.Edit, L("Permission:Events.Edit"));
        eventsPermission.AddChild(EventGatePermissions.Events.Delete, L("Permission:Events.Delete"));
        eventsPermission.AddChild(EventGatePermissions.Events.Publish, L("Permission:Events.Publish"));

        // Bookings
        var bookingsPermission = eventGateGroup.AddPermission(EventGatePermissions.Bookings.Default, L("Permission:Bookings"));
        bookingsPermission.AddChild(EventGatePermissions.Bookings.Create, L("Permission:Bookings.Create"));
        bookingsPermission.AddChild(EventGatePermissions.Bookings.Edit, L("Permission:Bookings.Edit"));
        bookingsPermission.AddChild(EventGatePermissions.Bookings.Cancel, L("Permission:Bookings.Cancel"));

        // Reports
        var reportsPermission = eventGateGroup.AddPermission(EventGatePermissions.Reports.Default, L("Permission:Reports"));
        reportsPermission.AddChild(EventGatePermissions.Reports.View, L("Permission:Reports.View"));
        reportsPermission.AddChild(EventGatePermissions.Reports.Export, L("Permission:Reports.Export"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<EventGateResource>(name);
    }
}
