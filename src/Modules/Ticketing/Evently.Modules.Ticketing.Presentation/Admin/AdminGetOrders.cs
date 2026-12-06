using Evently.Modules.Ticketing.Application.Orders.Queries.GetOrders;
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
internal sealed class AdminGetOrders : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/orders", async (
            Guid customerId,
            IQueryHandler<GetOrdersQuery, IReadOnlyCollection<GetOrdersViewModel>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<GetOrdersViewModel>> result = await handler.Handle(
                new GetOrdersQuery(customerId),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetAnyOrder)
        .WithName("AdminGetOrders")
        .Produces<IReadOnlyCollection<GetOrdersViewModel>>()
        .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status403Forbidden)
        .WithTags(Tags.Admin);
    }
}
