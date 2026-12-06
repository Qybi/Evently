using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketsForOrder;

internal sealed class GetAnyTicketsForOrderQueryHandler(ITicketQueries ticketQueries)
    : IQueryHandler<GetAnyTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>>
{
    public async Task<Result<IReadOnlyCollection<TicketViewModel>>> Handle(GetAnyTicketsForOrderQuery request, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<TicketViewModel> result = await ticketQueries.GetAnyTicketsForOrderAsync(request.OrderId, cancellationToken);

        return Result.Success(result);
    }
}
