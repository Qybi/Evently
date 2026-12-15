namespace Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;

public sealed record CheckInViewModel(Guid TicketId, string Code, string AttendeeFirstName, string AttendeeLastName, DateTime CheckedInAtUtc);
