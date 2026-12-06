namespace Evently.Modules.Users.Domain.Users;

public sealed class Permission
{
    public static readonly Permission GetUser = new("users:read");
    public static readonly Permission ModifyUser = new("users:update");
    public static readonly Permission GetEvents = new("events:read");
    public static readonly Permission SearchEvents = new("events:search");
    public static readonly Permission ModifyEvents = new("events:update");
    public static readonly Permission GetTicketTypes = new("ticket-types:read");
    public static readonly Permission ModifyTicketTypes = new("ticket-types:update");
    public static readonly Permission GetCategories = new("categories:read");
    public static readonly Permission ModifyCategories = new("categories:update");
    public static readonly Permission GetCart = new("carts:read");
    public static readonly Permission AddToCart = new("carts:add");
    public static readonly Permission RemoveFromCart = new("carts:remove");
    public static readonly Permission GetOrders = new("orders:read");
    public static readonly Permission CreateOrder = new("orders:create");
    public static readonly Permission GetTickets = new("tickets:read");
    public static readonly Permission CheckInTicket = new("tickets:check-in");
    public static readonly Permission GetEventStatistics = new("event-statistics:read");

    // Admin: read any customer's orders / tickets. Never part of DefaultForNewUser.
    public static readonly Permission GetAnyOrder = new("orders:read-any");
    public static readonly Permission GetAnyTicket = new("tickets:read-any");

    // Template copied onto a user at registration, not a live link like a role was.
    // Must stay below the fields it references: static fields initialize in source order.
    public static readonly Permission[] DefaultForNewUser =
    [
        GetUser,
        ModifyUser,
        SearchEvents,
        GetTicketTypes,
        GetCart,
        AddToCart,
        RemoveFromCart,
        GetOrders,
        CreateOrder,
        GetTickets,
        CheckInTicket
    ];

    public Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }
}
