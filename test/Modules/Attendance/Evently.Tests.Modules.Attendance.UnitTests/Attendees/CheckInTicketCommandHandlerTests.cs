using AwesomeAssertions;
using Evently.Modules.Attendance.Application.Abstractions.Data;
using Evently.Modules.Attendance.Application.Attendees;
using Evently.Modules.Attendance.Application.Attendees.Commands.CheckInTicket;
using Evently.Modules.Attendance.Application.Tickets;
using Evently.Modules.Attendance.Domain.Attendees;
using Evently.Modules.Attendance.Domain.Attendees.Errors;
using Evently.Modules.Attendance.Domain.Events;
using Evently.Modules.Attendance.Domain.Tickets;
using Evently.Shared.Domain;
using Evently.Tests.Modules.Attendance.UnitTests.Abstractions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Evently.Tests.Modules.Attendance.UnitTests.Attendees;

public class CheckInTicketCommandHandlerTests : BaseTest
{
    private readonly IAttendeeRepository _attendeeRepository = Substitute.For<IAttendeeRepository>();
    private readonly ITicketRepository _ticketRepository = Substitute.For<ITicketRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CheckInTicketCommandHandler _handler;

    public CheckInTicketCommandHandlerTests()
    {
        _handler = new CheckInTicketCommandHandler(
            _attendeeRepository,
            _ticketRepository,
            _unitOfWork,
            NullLogger<CheckInTicketCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenAttendeeDoesNotExist()
    {
        // Arrange
        var attendee = Attendee.Create(
            Guid.NewGuid(),
            Faker.Internet.Email(),
            Faker.Name.FirstName(),
            Faker.Name.LastName());

        var @event = Event.Create(
            Guid.NewGuid(),
            Faker.Music.Genre(),
            Faker.Music.Genre(),
            Faker.Address.StreetAddress(),
            DateTime.UtcNow,
            null);

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, $"tc_{Guid.CreateVersion7()}");

        _ticketRepository.GetByCodeAsync(ticket.Code).Returns(ticket);
        _attendeeRepository.GetAsync(ticket.AttendeeId).Returns((Attendee?)null);

        // Act
        Result<CheckInViewModel> result = await _handler.Handle(new CheckInTicketCommand(@event.Id, ticket.Code));

        // Assert
        result.Error.Should().Be(AttendeeErrors.NotFound(ticket.AttendeeId));
        await _unitOfWork.DidNotReceive().SaveChangesAsync();
    }
}
