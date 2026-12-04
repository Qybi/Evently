using Evently.Modules.Attendance.Application.EventStatistics;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Evently.Modules.Attendance.Infrastructure.DocumentDb;

// The MongoDB counterpart of an EF IEntityTypeConfiguration: keeps storage details out of the Application layer
internal static class EventStatisticsClassMap
{
    internal static void Register()
    {
        BsonClassMap.TryRegisterClassMap<EventStatistics>(classMap =>
        {
            classMap.AutoMap();
            classMap.MapIdMember(eventStatistics => eventStatistics.EventId);
        });
    }

    internal static IMongoCollection<EventStatistics> GetEventStatisticsCollection(this IMongoClient mongoClient)
    {
        return mongoClient
            .GetDatabase(DocumentDbSettings.DatabaseName)
            .GetCollection<EventStatistics>(DocumentDbSettings.Collections.EventStatistics);
    }
}
