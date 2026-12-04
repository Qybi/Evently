namespace Evently.Modules.Attendance.Application.EventStatistics;

// Write side of the event statistics read model, used only by the projections.
// Every method is a single atomic update on one document, so concurrent projections for the same event
// never overwrite each other, and updating a document that does not exist is a no-op.
public interface IEventStatisticsRepository
{
    // Insert or replace: safe to repeat when a projection is retried after the write already succeeded
    Task UpsertAsync(EventStatistics eventStatistics, CancellationToken cancellationToken = default);

    Task SetTicketsSoldAsync(Guid eventId, int ticketsSold, CancellationToken cancellationToken = default);

    Task SetAttendeesCheckedInAsync(Guid eventId, int attendeesCheckedIn, CancellationToken cancellationToken = default);

    Task AddDuplicateCheckInTicketAsync(Guid eventId, string ticketCode, CancellationToken cancellationToken = default);

    Task AddInvalidCheckInTicketAsync(Guid eventId, string ticketCode, CancellationToken cancellationToken = default);
}
