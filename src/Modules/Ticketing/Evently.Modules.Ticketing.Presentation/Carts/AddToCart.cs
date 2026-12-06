using Evently.Modules.Ticketing.Application.Abstractions.Authentication;
using Evently.Modules.Ticketing.Application.Carts.AddItemToCart;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Evently.Shared.Presentation.ApiResults;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Ticketing.Presentation.Carts;

internal sealed class AddToCart : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("carts/add", async (
            Request request,
            ICustomerContext customerContext,
            ICommandHandler<AddItemToCartCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(
                new AddItemToCartCommand(
                    customerContext.CustomerId,
                    request.TicketTypeId,
                    request.Quantity),
                cancellationToken);

            return result.Match(() => Results.Ok(), ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.AddToCart)
        .WithName("AddToCart")
        .Produces(StatusCodes.Status200OK)
        .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status404NotFound)
        .WithTags(Tags.Carts);
    }

    internal sealed class Request
    {
        public Guid TicketTypeId { get; init; }

        public decimal Quantity { get; init; }
    }
}
