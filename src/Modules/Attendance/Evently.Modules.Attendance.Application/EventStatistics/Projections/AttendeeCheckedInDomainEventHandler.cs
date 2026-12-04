using Evently.Modules.Attendance.Application.Tickets;
using Evently.Modules.Attendance.Domain.Attendees.DomainEvents;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Attendance.Application.EventStatistics.Projections;

internal sealed class AttendeeCheckedInDomainEventHandler(
    IEventStatisticsRepository eventStatisticsRepository,
    ITicketQueries ticketQueries)
    : DomainEventHandler<AttendeeCheckedInDomainEvent>
{
    public override async Task Handle(
        AttendeeCheckedInDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        // Recounted from the write side instead of incremented, so a retried or out-of-order event still converges
        int attendeesCheckedIn = await ticketQueries.CountAttendeesCheckedInAsync(
            domainEvent.EventId,
            cancellationToken);

        await eventStatisticsRepository.SetAttendeesCheckedInAsync(
            domainEvent.EventId,
            attendeesCheckedIn,
            cancellationToken);
    }
}
