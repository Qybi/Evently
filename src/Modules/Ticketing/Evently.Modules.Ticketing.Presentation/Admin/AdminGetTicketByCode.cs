using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketByCode;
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
internal sealed class AdminGetTicketByCode : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/tickets/code/{code}", async (
            string code,
            IQueryHandler<GetAnyTicketByCodeQuery, TicketViewModel> handler,
            CancellationToken cancellationToken) =>
        {
            Result<TicketViewModel> result = await handler.Handle(
                new GetAnyTicketByCodeQuery(code),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyTicket)
        .WithName("AdminGetTicketByCode")
        .Produces<TicketViewModel>()
        .ProducesProblems(StatusCodes.Status403Forbidden, StatusCodes.Status404NotFound)
        .WithTags(Tags.Admin);
    }
}
