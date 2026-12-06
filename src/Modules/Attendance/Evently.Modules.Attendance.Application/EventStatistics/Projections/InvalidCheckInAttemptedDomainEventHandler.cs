using Evently.Modules.Attendance.Domain.Attendees.DomainEvents;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Attendance.Application.EventStatistics.Projections;

internal sealed class InvalidCheckInAttemptedDomainEventHandler(IEventStatisticsRepository eventStatisticsRepository)
    : DomainEventHandler<InvalidCheckInAttemptedDomainEvent>
{
    public override async Task Handle(
        InvalidCheckInAttemptedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        TicketModel ticketModel = new()
        {
            EventId =  domainEvent.EventId,
            AttendeeId =  domainEvent.AttendeeId,
            TicketCode = domainEvent.TicketCode,
            TicketId =  domainEvent.TicketId
        };
        
        await eventStatisticsRepository.AddInvalidCheckInTicketAsync(ticketModel, cancellationToken);
    }
}
