using AwesomeAssertions;
using Evently.Modules.Ticketing.Application.Carts.AddItemToCart;
using Evently.Modules.Ticketing.Application.Orders.Commands.CreateOrder;
using Evently.Modules.Ticketing.Application.Orders.Queries.GetAnyOrder;
using Evently.Modules.Ticketing.Application.Orders.Queries.GetOrder;
using Evently.Modules.Ticketing.Application.Orders.Queries.GetOrders;
using Evently.Modules.Ticketing.Application.Orders.ViewModels;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicket;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketByCode;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetAnyTicketsForOrder;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicket;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketByCode;
using Evently.Modules.Ticketing.Application.Tickets.Queries.GetTicketForOrder;
using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Domain.Orders.Errors;
using Evently.Modules.Ticketing.Domain.Tickets.Errors;
using Evently.Shared.Domain;
using Evently.Tests.Modules.Ticketing.IntegrationTests.Abstractions;

namespace Evently.Tests.Modules.Ticketing.IntegrationTests.Orders;

// Guide 05: a customer reads only their own orders and tickets; someone else's is a 404, as if it did not exist.
// The GetAny* queries (admin endpoints, internal handlers) are unscoped.
public class OwnershipTests : BaseIntegrationTest
{
    private const decimal Quantity = 1;

    public OwnershipTests(IntegrationTestWebAppFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task GetOrder_Should_ReturnNotFound_WhenOrderBelongsToAnotherCustomer()
    {
        //Arrange
        (Guid ownerId, Guid orderId) = await CreateOrderAsync();
        Guid otherId = await CreateCustomerAsync(Guid.NewGuid());

        //Act
        Result<GetOrderViewModel> asOther = await SendQuery<GetOrderQuery, GetOrderViewModel>(new GetOrderQuery(orderId, otherId));
        Result<GetOrderViewModel> asOwner = await SendQuery<GetOrderQuery, GetOrderViewModel>(new GetOrderQuery(orderId, ownerId));
        Result<GetOrderViewModel> unscoped = await SendQuery<GetAnyOrderQuery, GetOrderViewModel>(new GetAnyOrderQuery(orderId));

        //Assert
        asOther.Error.Should().Be(OrderErrors.NotFound(orderId));
        asOwner.Value.Id.Should().Be(orderId);
        unscoped.Value.Id.Should().Be(orderId);
    }

    [Fact]
    public async Task TicketQueries_Should_HideTickets_WhenTicketsBelongToAnotherCustomer()
    {
        //Arrange
        (Guid ownerId, Guid orderId) = await CreateOrderAsync();
        Guid otherId = await CreateCustomerAsync(Guid.NewGuid());
        TicketViewModel ticket = (await WaitForTicketsAsync(orderId, ownerId)).Single();

        //Act
        Result<TicketViewModel> byIdAsOther = await SendQuery<GetTicketQuery, TicketViewModel>(new GetTicketQuery(ticket.Id, otherId));
        Result<TicketViewModel> byCodeAsOther = await SendQuery<GetTicketByCodeQuery, TicketViewModel>(new GetTicketByCodeQuery(ticket.Code, otherId));
        Result<IReadOnlyCollection<TicketViewModel>> forOrderAsOther =
            await SendQuery<GetTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>>(new GetTicketsForOrderQuery(orderId, otherId));

        Result<TicketViewModel> byIdAsOwner = await SendQuery<GetTicketQuery, TicketViewModel>(new GetTicketQuery(ticket.Id, ownerId));
        Result<TicketViewModel> byCodeAsOwner = await SendQuery<GetTicketByCodeQuery, TicketViewModel>(new GetTicketByCodeQuery(ticket.Code, ownerId));

        Result<TicketViewModel> byIdUnscoped = await SendQuery<GetAnyTicketQuery, TicketViewModel>(new GetAnyTicketQuery(ticket.Id));
        Result<TicketViewModel> byCodeUnscoped = await SendQuery<GetAnyTicketByCodeQuery, TicketViewModel>(new GetAnyTicketByCodeQuery(ticket.Code));
        Result<IReadOnlyCollection<TicketViewModel>> forOrderUnscoped =
            await SendQuery<GetAnyTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>>(new GetAnyTicketsForOrderQuery(orderId));

        //Assert
        byIdAsOther.Error.Should().Be(TicketErrors.NotFound(ticket.Id));
        byCodeAsOther.Error.Should().Be(TicketErrors.NotFound(ticket.Code));
        forOrderAsOther.Value.Should().BeEmpty();

        byIdAsOwner.Value.Id.Should().Be(ticket.Id);
        byCodeAsOwner.Value.Id.Should().Be(ticket.Id);

        byIdUnscoped.Value.Id.Should().Be(ticket.Id);
        byCodeUnscoped.Value.Id.Should().Be(ticket.Id);
        forOrderUnscoped.Value.Should().ContainSingle(t => t.Id == ticket.Id);
    }

    private async Task<(Guid CustomerId, Guid OrderId)> CreateOrderAsync()
    {
        Guid customerId = await CreateCustomerAsync(Guid.NewGuid());
        var eventId = Guid.NewGuid();
        var ticketTypeId = Guid.NewGuid();

        await CreateEventWithTicketTypeAsync(eventId, ticketTypeId, Quantity);
        await SendCommand(new AddItemToCartCommand(customerId, ticketTypeId, Quantity));
        (await SendCommand(new CreateOrderCommand(customerId))).IsSuccess.Should().BeTrue();

        Result<IReadOnlyCollection<GetOrdersViewModel>> orders =
            await SendQuery<GetOrdersQuery, IReadOnlyCollection<GetOrdersViewModel>>(new GetOrdersQuery(customerId));

        return (customerId, orders.Value.Single().Id);
    }

    // Tickets are issued asynchronously by the outbox job.
    private async Task<IReadOnlyCollection<TicketViewModel>> WaitForTicketsAsync(Guid orderId, Guid customerId)
    {
        IReadOnlyCollection<TicketViewModel> tickets = [];
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        DateTime endTimeUtc = DateTime.UtcNow.AddSeconds(40);

        while (tickets.Count == 0 && DateTime.UtcNow < endTimeUtc && await timer.WaitForNextTickAsync())
        {
            tickets = (await SendQuery<GetTicketsForOrderQuery, IReadOnlyCollection<TicketViewModel>>(
                new GetTicketsForOrderQuery(orderId, customerId))).Value;
        }

        tickets.Should().HaveCount((int)Quantity);

        return tickets;
    }
}
