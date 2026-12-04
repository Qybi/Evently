using Evently.Modules.Attendance.Domain.Events.DomainEvents;
using Evently.Shared.Application.Messaging;
using EventStatisticsEntity = Evently.Modules.Attendance.Application.EventStatistics.EventStatistics;

namespace Evently.Modules.Attendance.Application.EventStatistics.Projections;

internal sealed class EventCreatedDomainEventHandler(IEventStatisticsRepository eventStatisticsRepository)
    : DomainEventHandler<EventCreatedDomainEvent>
{
    public override async Task Handle(
        EventCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        var eventStatistics = EventStatisticsEntity.Create(
            domainEvent.EventId,
            domainEvent.Title,
            domainEvent.Description,
            domainEvent.Location,
            domainEvent.StartsAtUtc,
            domainEvent.EndsAtUtc);

        await eventStatisticsRepository.UpsertAsync(eventStatistics, cancellationToken);
    }
}
