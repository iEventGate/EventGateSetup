namespace EventGate.Permissions;

public static class EventGatePermissions
{
    public const string GroupName = "EventGate";

    // Dashboard
    public const string Dashboard = GroupName + ".Dashboard";

    // Company Management
    public static class Company
    {
        public const string Default = GroupName + ".Company";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    // Vendor Management
    public static class Vendor
    {
        public const string Default = GroupName + ".Vendor";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    // Events
    public static class Events
    {
        public const string Default = GroupName + ".Events";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Publish = Default + ".Publish";
    }

    // Bookings
    public static class Bookings
    {
        public const string Default = GroupName + ".Bookings";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Cancel = Default + ".Cancel";
    }

    // Reports
    public static class Reports
    {
        public const string Default = GroupName + ".Reports";
        public const string View = Default + ".View";
        public const string Export = Default + ".Export";
    }
}
