using Evently.Modules.Attendance.Application.Tickets.Queries.ViewModels;

namespace Evently.Modules.Attendance.Application.Tickets;

public interface ITicketQueries
{
    Task<IReadOnlyCollection<TicketViewModel>> GetTicketsForAttendeeAsync(Guid attendeeId, CancellationToken cancellationToken = default);

    Task<int> CountTicketsSoldAsync(Guid eventId, CancellationToken cancellationToken = default);

    Task<int> CountAttendeesCheckedInAsync(Guid eventId, CancellationToken cancellationToken = default);
}
