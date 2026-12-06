using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Domain.Tickets.Errors;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketByCode;

internal sealed class GetAnyTicketByCodeQueryHandler(ITicketQueries ticketQueries)
    : IQueryHandler<GetAnyTicketByCodeQuery, TicketViewModel>
{
    public async Task<Result<TicketViewModel>> Handle(GetAnyTicketByCodeQuery request, CancellationToken cancellationToken = default)
    {
        TicketViewModel? result = await ticketQueries.GetAnyTicketByCodeAsync(request.Code, cancellationToken);

        if (result is null)
        {
            return Result.Failure<TicketViewModel>(TicketErrors.NotFound(request.Code));
        }

        return result;
    }
}
