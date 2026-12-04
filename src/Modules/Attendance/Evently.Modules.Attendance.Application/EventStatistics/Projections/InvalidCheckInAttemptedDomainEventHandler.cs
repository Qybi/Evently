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
        await eventStatisticsRepository.AddInvalidCheckInTicketAsync(
            domainEvent.EventId,
            domainEvent.TicketCode,
            cancellationToken);
    }
}
