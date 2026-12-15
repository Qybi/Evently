using AwesomeAssertions;
using Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;
using Evently.Modules.Attendance.Domain.Tickets.Errors;
using Evently.Shared.Domain;
using Evently.Tests.Modules.Attendance.IntegrationTests.Abstractions;

namespace Evently.Tests.Modules.Attendance.IntegrationTests.Attendees;

public class CheckInTicketTests : BaseIntegrationTest
{
    public CheckInTicketTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    // "Attendee does not exist" moved to the unit tests (CheckInTicketCommandHandlerTests):
    // the database cannot hold a ticket without its attendee, so an integration test cannot set it up.

    [Fact]
    public async Task Should_ReturnFailure_WhenTicketDoesNotExist()
    {
        // Arrange
        Guid eventId = await CreateEventAsync(Guid.NewGuid());
        CheckInTicketCommand command = new(eventId, $"tc_{Guid.CreateVersion7()}");

        // Act
        Result result = await SendCommand<CheckInTicketCommand, CheckInViewModel>(command);

        // Assert
        result.Error.Should().Be(TicketErrors.NotFound(command.TicketCode));
    }

    [Fact]
    public async Task Should_ReturnSuccess_WhenAttendeeCheckedIn()
    {
        //Arrange
        Guid attendeeId = await CreateAttendeeAsync(Guid.NewGuid());
        Guid eventId = await CreateEventAsync(Guid.NewGuid());
        string ticketCode = await CreateTicketAsync(Guid.NewGuid(), attendeeId, eventId, $"tc_{Guid.CreateVersion7()}");

        var command = new CheckInTicketCommand(eventId, ticketCode);

        //Act
        Result result = await SendCommand<CheckInTicketCommand, CheckInViewModel>(command);

        //Assert
        result.IsSuccess.Should().BeTrue();
    }
}
