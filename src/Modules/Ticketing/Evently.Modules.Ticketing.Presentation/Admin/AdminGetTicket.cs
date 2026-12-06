using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicket;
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
internal sealed class AdminGetTicket : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/tickets/{id}", async (
            Guid id,
            IQueryHandler<GetAnyTicketQuery, TicketViewModel> handler,
            CancellationToken cancellationToken) =>
        {
            Result<TicketViewModel> result = await handler.Handle(
                new GetAnyTicketQuery(id),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyTicket)
        .WithName("AdminGetTicket")
        .Produces<TicketViewModel>()
        .ProducesProblems(StatusCodes.Status403Forbidden, StatusCodes.Status404NotFound)
        .WithTags(Tags.Admin);
    }
}
