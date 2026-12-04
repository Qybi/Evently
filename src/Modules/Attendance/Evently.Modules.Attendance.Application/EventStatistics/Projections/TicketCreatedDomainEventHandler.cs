using Evently.Modules.Attendance.Application.Tickets;
using Evently.Modules.Attendance.Domain.Tickets.DomainEvents;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Attendance.Application.EventStatistics.Projections;

internal sealed class TicketCreatedDomainEventHandler(
    IEventStatisticsRepository eventStatisticsRepository,
    ITicketQueries ticketQueries)
    : DomainEventHandler<TicketCreatedDomainEvent>
{
    public override async Task Handle(
        TicketCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        // Recounted from the write side instead of incremented, so a retried or out-of-order event still converges
        int ticketsSold = await ticketQueries.CountTicketsSoldAsync(domainEvent.EventId, cancellationToken);

        await eventStatisticsRepository.SetTicketsSoldAsync(domainEvent.EventId, ticketsSold, cancellationToken);
    }
}
