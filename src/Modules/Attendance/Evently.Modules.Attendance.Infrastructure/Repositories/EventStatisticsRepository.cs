using Evently.Modules.Attendance.Application.EventStatistics;
using Evently.Modules.Attendance.Infrastructure.DocumentDb;
using MongoDB.Driver;

namespace Evently.Modules.Attendance.Infrastructure.Repositories;

internal sealed class EventStatisticsRepository(IMongoClient mongoClient) : IEventStatisticsRepository
{
    private static readonly UpdateDefinitionBuilder<EventStatistics> Update = Builders<EventStatistics>.Update;

    private readonly IMongoCollection<EventStatistics> _collection = mongoClient.GetEventStatisticsCollection();

    public async Task UpsertAsync(EventStatistics eventStatistics, CancellationToken cancellationToken = default)
    {
        await _collection.ReplaceOneAsync(
            s => s.EventId == eventStatistics.EventId,
            eventStatistics,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public async Task SetTicketsSoldAsync(Guid eventId, int ticketsSold, CancellationToken cancellationToken = default)
    {
        await UpdateAsync(eventId, Update.Set(s => s.TicketsSold, ticketsSold), cancellationToken);
    }

    public async Task SetAttendeesCheckedInAsync(
        Guid eventId,
        int attendeesCheckedIn,
        CancellationToken cancellationToken = default)
    {
        await UpdateAsync(eventId, Update.Set(s => s.AttendeesCheckedIn, attendeesCheckedIn), cancellationToken);
    }

    // $push is not idempotent: a projection retried after this write succeeded records the ticket code twice
    public async Task AddDuplicateCheckInTicketAsync(
        Guid eventId,
        string ticketCode,
        CancellationToken cancellationToken = default)
    {
        await UpdateAsync(eventId, Update.Push(s => s.DuplicateCheckInTickets, ticketCode), cancellationToken);
    }

    public async Task AddInvalidCheckInTicketAsync(
        Guid eventId,
        string ticketCode,
        CancellationToken cancellationToken = default)
    {
        await UpdateAsync(eventId, Update.Push(s => s.InvalidCheckInTickets, ticketCode), cancellationToken);
    }

    // No upsert: a missing document (event never projected) is left alone, as before
    private async Task UpdateAsync(
        Guid eventId,
        UpdateDefinition<EventStatistics> update,
        CancellationToken cancellationToken)
    {
        await _collection.UpdateOneAsync(s => s.EventId == eventId, update, cancellationToken: cancellationToken);
    }
}
