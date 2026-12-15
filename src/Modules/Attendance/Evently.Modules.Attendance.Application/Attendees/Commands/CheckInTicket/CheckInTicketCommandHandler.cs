using Evently.Modules.Attendance.Application.Abstractions.Data;
using Evently.Modules.Attendance.Application.Tickets;
using Evently.Modules.Attendance.Domain.Attendees;
using Evently.Modules.Attendance.Domain.Attendees.Errors;
using Evently.Modules.Attendance.Domain.Tickets;
using Evently.Modules.Attendance.Domain.Tickets.Errors;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;

internal sealed class CheckInTicketCommandHandler(
    IAttendeeRepository attendeeRepository,
    ITicketRepository ticketRepository,
    IUnitOfWork unitOfWork,
    ILogger<CheckInTicketCommandHandler> logger) : ICommandHandler<CheckInTicketCommand, CheckInViewModel>
{
    public async Task<Result<CheckInViewModel>> Handle(CheckInTicketCommand request,
        CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await ticketRepository.GetByCodeAsync(request.TicketCode, cancellationToken);

        if (ticket is null)
        {
            return Result.Failure<CheckInViewModel>(TicketErrors.NotFound(request.TicketCode));
        }

        Attendee? attendee = await attendeeRepository.GetAsync(ticket.AttendeeId, cancellationToken);

        if (attendee is null)
        {
            return Result.Failure<CheckInViewModel>(AttendeeErrors.NotFound(ticket.AttendeeId));
        }

        Result result = attendee.CheckIn(ticket, request.EventId);

        // Saved on failure too, so the invalid/duplicate check-in domain events get dispatched
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (result.IsFailure)
        {
            logger.LogWarning(
                "Check in failed: {AttendeeId}, {TicketId}, {@Error}",
                attendee.Id,
                ticket.Id,
                result.Error);

            return Result.Failure<CheckInViewModel>(result.Error);
        }

        return Result.Success(new CheckInViewModel(
            ticket.Id,
            ticket.Code,
            attendee.FirstName,
            attendee.LastName,
            ticket.UsedAtUtc!.Value)
        );
    }
}
