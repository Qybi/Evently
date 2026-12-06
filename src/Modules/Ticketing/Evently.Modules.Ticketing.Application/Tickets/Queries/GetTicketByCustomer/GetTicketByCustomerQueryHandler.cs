using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketByCustomer;

internal sealed class GetTicketByCustomerQueryHandler(ITicketQueries ticketQueries)
    : IQueryHandler<GetTicketByCustomerQuery, IReadOnlyCollection<CustomerTicketViewModel>>
{
    public async Task<Result<IReadOnlyCollection<CustomerTicketViewModel>>> Handle(GetTicketByCustomerQuery request,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<CustomerTicketViewModel> tickets =
            await ticketQueries.GetCustomerTicketsAsync(request.CustomerId, cancellationToken);

        return Result.Success(tickets);
    }
}
