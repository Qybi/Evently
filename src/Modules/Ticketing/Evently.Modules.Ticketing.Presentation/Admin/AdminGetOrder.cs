using Evently.Modules.Ticketing.Application.Orders.Queries.GetAnyOrder;
using Evently.Modules.Ticketing.Application.Orders.ViewModels;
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
internal sealed class AdminGetOrder : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/orders/{id}", async (
            Guid id,
            IQueryHandler<GetAnyOrderQuery, GetOrderViewModel> handler,
            CancellationToken cancellationToken) =>
        {
            Result<GetOrderViewModel> result = await handler.Handle(
                new GetAnyOrderQuery(id),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyOrder)
        .WithName("AdminGetOrder")
        .Produces<GetOrderViewModel>()
        .ProducesProblems(StatusCodes.Status403Forbidden, StatusCodes.Status404NotFound)
        .WithTags(Tags.Admin);
    }
}
