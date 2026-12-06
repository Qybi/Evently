using Evently.Modules.Attendance.Domain.Attendees.DomainEvents;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Attendance.Application.EventStatistics.Projections;

internal sealed class DuplicateCheckInAttemptedDomainEventHandler(IEventStatisticsRepository eventStatisticsRepository)
    : DomainEventHandler<DuplicateCheckInAttemptedDomainEvent>
{
    public override async Task Handle(
        DuplicateCheckInAttemptedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        TicketModel ticketModel = new()
        {
            EventId =  domainEvent.EventId,
            AttendeeId =  domainEvent.AttendeeId,
            TicketCode = domainEvent.TicketCode,
            TicketId =  domainEvent.TicketId
        };
        
        await eventStatisticsRepository.AddDuplicateCheckInTicketAsync(ticketModel, cancellationToken);
    }
}
