using Evently.Modules.Ticketing.Application.Abstractions.Authentication;
using Evently.Modules.Ticketing.Application.Carts.ClearCart;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Evently.Shared.Presentation.ApiResults;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Ticketing.Presentation.Carts;

internal sealed class ClearCart : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("carts", async (
            ICustomerContext customerContext,
            ICommandHandler<ClearCartCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new ClearCartCommand(customerContext.CustomerId), cancellationToken);

            return result.Match(() => Results.Ok(), ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.RemoveFromCart)
        .WithName("ClearCart")
        .Produces(StatusCodes.Status200OK)
        .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status404NotFound)
        .WithTags(Tags.Carts);
    }
}
