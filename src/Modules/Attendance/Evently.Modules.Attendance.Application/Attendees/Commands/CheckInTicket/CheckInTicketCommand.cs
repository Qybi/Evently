using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;

public sealed record CheckInTicketCommand(Guid EventId, string TicketCode) : ICommand<CheckInViewModel>;
