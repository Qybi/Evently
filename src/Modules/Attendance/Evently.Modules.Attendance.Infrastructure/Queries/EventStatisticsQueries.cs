using Evently.Modules.Attendance.Application.EventStatistics;
using Evently.Modules.Attendance.Application.EventStatistics.Mappers;
using Evently.Modules.Attendance.Application.EventStatistics.ViewModels;
using Evently.Modules.Attendance.Infrastructure.DocumentDb;
using MongoDB.Driver;

namespace Evently.Modules.Attendance.Infrastructure.Queries;

internal sealed class EventStatisticsQueries(IMongoClient mongoClient) : IEventStatisticsQueries
{
    private readonly IMongoCollection<EventStatistics> _collection = mongoClient.GetEventStatisticsCollection();

    public async Task<GetEventStatisticsViewModel?> GetAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        EventStatistics? eventStatistics = await _collection
            .Find(s => s.EventId == eventId)
            .FirstOrDefaultAsync(cancellationToken);

        return eventStatistics?.ToViewModel();
    }
}
