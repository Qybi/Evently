using Evently.Modules.Ticketing.Domain.Events;
using Evently.Modules.Ticketing.Domain.Tickets;
using Evently.Modules.Ticketing.Domain.TicketTypes;

namespace Evently.Modules.Ticketing.Application.Tickets.Mappers;

public sealed class CustomerTicketSource
{
    public required Ticket Ticket { get; init; }
    public required Event Event { get; init; }
    public required TicketType TicketType { get; init; }
}
