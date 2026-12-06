using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Domain.Tickets.Errors;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicket;

internal sealed class GetAnyTicketQueryHandler(ITicketQueries ticketQueries)
    : IQueryHandler<GetAnyTicketQuery, TicketViewModel>
{
    public async Task<Result<TicketViewModel>> Handle(GetAnyTicketQuery request, CancellationToken cancellationToken = default)
    {
        TicketViewModel? result = await ticketQueries.GetAnyTicketAsync(request.TicketId, cancellationToken);

        if (result is null)
        {
            return Result.Failure<TicketViewModel>(TicketErrors.NotFound(request.TicketId));
        }

        return result;
    }
}
