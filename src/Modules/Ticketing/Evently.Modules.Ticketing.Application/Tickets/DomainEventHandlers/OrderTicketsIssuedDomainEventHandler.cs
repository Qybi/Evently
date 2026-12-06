using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketsForOrder;
using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Domain.Orders.DomainEvents;
using Evently.Shared.Application.Exceptions;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Tickets.DomainEventHandlers;

internal sealed class OrderTicketsIssuedDomainEventHandler(IQueryHandler<GetAnyTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>> handler)
    : DomainEventHandler<OrderTicketsIssuedDomainEvent>
{
    public override async Task Handle(
        OrderTicketsIssuedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        Result<IReadOnlyCollection<TicketViewModel>> result = await handler.Handle(
            new GetAnyTicketsForOrderQuery(domainEvent.OrderId), cancellationToken);

        if (result.IsFailure)
        {
            throw new EventlyException(nameof(GetAnyTicketsForOrderQuery), result.Error);
        }

        // Send ticket confirmation notification.
    }
}
