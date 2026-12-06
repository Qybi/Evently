using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketsForOrder;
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
internal sealed class AdminGetTicketsForOrder : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/tickets/order/{orderId}", async (
            Guid orderId,
            IQueryHandler<GetAnyTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<TicketViewModel>> result = await handler.Handle(
                new GetAnyTicketsForOrderQuery(orderId),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyTicket)
        .WithName("AdminGetTicketsForOrder")
        .Produces<IReadOnlyCollection<TicketViewModel>>()
        .ProducesProblems(StatusCodes.Status403Forbidden)
        .WithTags(Tags.Admin);
    }
}
