namespace Evently.Modules.Attendance.Infrastructure.DocumentDb;

// One MongoDB database per module, the document-store counterpart of the module's Postgres schema
internal static class DocumentDbSettings
{
    internal const string DatabaseName = "attendance";

    internal static class Collections
    {
        internal const string EventStatistics = "event-statistics";
    }
}
