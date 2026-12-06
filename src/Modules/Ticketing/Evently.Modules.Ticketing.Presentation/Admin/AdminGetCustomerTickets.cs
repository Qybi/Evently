using Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketByCustomer;
using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Evently.Shared.Presentation.ApiResults;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Ticketing.Presentation.Admin;

// Admin: unscoped by owner. Route under admin/ so it can never be confused with the customer endpoint,
// and its own permission, never granted by default.
internal sealed class AdminGetCustomerTickets : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/tickets", async (
            Guid customerId,
            IQueryHandler<GetTicketByCustomerQuery, IReadOnlyCollection<CustomerTicketViewModel>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<CustomerTicketViewModel>> result = await handler.Handle(
                new GetTicketByCustomerQuery(customerId),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyTicket)
        .WithName("AdminGetCustomerTickets")
        .Produces<IReadOnlyCollection<CustomerTicketViewModel>>()
        .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status403Forbidden)
        .WithTags(Tags.Admin);
    }
}
