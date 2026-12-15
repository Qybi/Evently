using Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;
using Evently.Shared.Presentation.ApiResults;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Attendance.Presentation.Attendees.Endpoints;

internal sealed class CheckInTicket : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("attendees/check-in", async (
                CheckInTicketRequest checkInTicketRequest,
                ICommandHandler<CheckInTicketCommand, CheckInViewModel> handler,
                CancellationToken cancellationToken) =>
            {
                Result<CheckInViewModel> result = await handler.Handle(
                    new CheckInTicketCommand(checkInTicketRequest.EventId, checkInTicketRequest.TicketCode),
                    cancellationToken);

                return result.Match(Results.Ok, ApiResults.Problem);
            })
            .RequireAuthorization(Permissions.CheckInTicket)
            .WithName("CheckInAttendee")
            .Produces<CheckInViewModel>()
            .ProducesProblems(StatusCodes.Status400BadRequest, StatusCodes.Status404NotFound)
            .WithTags(Tags.Attendees);
    }

    internal sealed class CheckInTicketRequest
    {
        public required Guid EventId { get; init; }
        public required string TicketCode { get; init; }
    }
}
