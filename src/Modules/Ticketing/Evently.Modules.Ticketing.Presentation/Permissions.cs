namespace Evently.Modules.Ticketing.Presentation;

internal static class Permissions
{
    internal const string GetCart = "carts:read";
    internal const string AddToCart = "carts:add";
    internal const string RemoveFromCart = "carts:remove";
    internal const string GetOrders = "orders:read";
    internal const string CreateOrder = "orders:create";
    internal const string GetTickets = "tickets:read";

    // Admin: read any customer's data, unscoped by owner. Never in Permission.DefaultForNewUser.
    internal const string GetAnyOrder = "orders:read-any";
    internal const string GetAnyTicket = "tickets:read-any";
}
