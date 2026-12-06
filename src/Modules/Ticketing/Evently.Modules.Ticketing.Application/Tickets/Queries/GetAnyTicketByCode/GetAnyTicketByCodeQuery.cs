using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketByCode;

// Unscoped by owner: admin endpoints (*:read-any) and internal handlers only.
public sealed record GetAnyTicketByCodeQuery(string Code) : IQuery<TicketViewModel>;
