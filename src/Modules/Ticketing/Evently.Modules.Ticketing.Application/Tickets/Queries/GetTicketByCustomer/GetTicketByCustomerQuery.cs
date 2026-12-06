using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketByCustomer;

public sealed record GetTicketByCustomerQuery(Guid CustomerId) : IQuery<IReadOnlyCollection<CustomerTicketViewModel>>;
