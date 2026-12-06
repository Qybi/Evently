using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicket;

// Unscoped by owner: admin endpoints (*:read-any) and internal handlers only.
public sealed record GetAnyTicketQuery(Guid TicketId) : IQuery<TicketViewModel>;
