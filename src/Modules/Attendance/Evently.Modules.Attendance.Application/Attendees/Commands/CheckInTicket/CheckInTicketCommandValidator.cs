using FluentValidation;

namespace Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;

internal sealed class CheckInTicketCommandValidator : AbstractValidator<CheckInTicketCommand>
{
    public CheckInTicketCommandValidator()
    {
        RuleFor(x => x.EventId).NotEmpty();
        RuleFor(x => x.TicketCode).NotEmpty();
    }
}
