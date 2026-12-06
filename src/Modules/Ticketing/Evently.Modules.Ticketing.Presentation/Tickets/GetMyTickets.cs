using Evently.Modules.Ticketing.Application.Abstractions.Authentication;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketByCustomer;
using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Evently.Shared.Presentation.ApiResults;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Ticketing.Presentation.Tickets;

internal sealed class GetMyTickets : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tickets/my-tickets", async (
                ICustomerContext customerContext,
                IQueryHandler<GetTicketByCustomerQuery, IReadOnlyCollection<CustomerTicketViewModel>> handler,
                CancellationToken cancellationToken) =>
            {
                Result<IReadOnlyCollection<CustomerTicketViewModel>> result =
                    await handler.Handle(new GetTicketByCustomerQuery(customerContext.CustomerId), cancellationToken);

                return result.Match(Results.Ok, ApiResults.Problem);
            })
            .RequireAuthorization(Permissions.GetTickets)
            .WithName("GetMyTickets")
            .Produces<IReadOnlyCollection<CustomerTicketViewModel>>()
            .ProducesProblems(StatusCodes.Status403Forbidden)
            .WithTags(Tags.Tickets);
    }
}
