using Evently.Shared.Domain.Errors;

namespace Evently.Modules.Attendance.Domain.Tickets.Errors;

public static class TicketErrors
{
    public static Error NotFound(Guid ticketId) =>
        Error.NotFound("Tickets.NotFound", $"The ticket with the identifier {ticketId} was not found");

    public static Error InvalidAttendeeOnCheckIn(Guid ticketId, Guid attendeeId) => Error.Problem( "Tickets.InvalidAttendeeOnCheckIn", $"The ticket id: {ticketId} is not related to attendee {attendeeId}");

    public static Error InvalidEventOnCheckIn(Guid ticketId, Guid eventId) =>
        Error.Problem("Tickets.InvalidEventOnCheckIn", $"The ticket id: {ticketId} is not related to event {eventId}");

    public static readonly Error DuplicateCheckIn = Error.Problem(
        "Tickets.DuplicateCheckIn",
        "The ticket was already checked in");
    
    public static Error NotFound(string code) =>
        Error.NotFound("Tickets.NotFound", $"The ticket with the code {code} was not found");
}
