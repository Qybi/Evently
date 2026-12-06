namespace Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;

public sealed record CustomerTicketViewModel(
    Guid Id,
    string Code,
    Guid OrderId,
    Guid EventId,
    string EventTitle,
    string EventLocation,
    DateTime EventStartsAtUtc,
    DateTime? EventEndsAtUtc,
    bool EventCanceled,
    Guid TicketTypeId,
    string TicketTypeName,
    bool Archived,
    DateTime CreatedAtUtc);
