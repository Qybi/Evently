using AwesomeAssertions;
using Evently.Modules.Attendance.Domain.Attendees;
using Evently.Modules.Attendance.Domain.Attendees.DomainEvents;
using Evently.Modules.Attendance.Domain.Events;
using Evently.Modules.Attendance.Domain.Tickets;
using Evently.Modules.Attendance.Domain.Tickets.DomainEvents;
using Evently.Modules.Attendance.Domain.Tickets.Errors;
using Evently.Shared.Domain;
using Evently.Tests.Modules.Attendance.UnitTests.Abstractions;

namespace Evently.Tests.Modules.Attendance.UnitTests.Attendees;

public class AttendeeTests : BaseTest
{
    [Fact]
    public void CheckIn_ShouldReturnAttendeeFailure_WhenTicketIsNotRelatedToAttendee()
    {
        //Arrange
        var attendee = Attendee.Create(
            Guid.NewGuid(),
            Faker.Internet.Email(),
            Faker.Name.FirstName(),
            Faker.Name.LastName());

        var otherAttendee = Attendee.Create(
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

        var ticket = Ticket.Create(Guid.NewGuid(), otherAttendee, @event, Faker.Random.String());

        //Act
        Result result = attendee.CheckIn(ticket, @event.Id);

        //Assert
        result.Error.Should().Be(TicketErrors.InvalidAttendeeOnCheckIn(ticket.Id, attendee.Id));
        InvalidCheckInAttemptedDomainEvent domainEvent = AssertDomainEventWasPublished<InvalidCheckInAttemptedDomainEvent>(attendee); 
        domainEvent.AttendeeId.Should().Be(attendee.Id);
    }

    [Fact]
    public void CheckIn_ShouldReturnEventFailure_WhenTicketIsNotRelatedToEvent()
    {
        //Arrange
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

        var otherEvent = Event.Create(
            Guid.NewGuid(),
            Faker.Music.Genre(),
            Faker.Music.Genre(),
            Faker.Address.StreetAddress(),
            DateTime.UtcNow.AddDays(1),
            null);

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, Faker.Random.String());

        //Act
        Result result = attendee.CheckIn(ticket, otherEvent.Id);

        //Assert
        result.Error.Should().Be(TicketErrors.InvalidEventOnCheckIn(ticket.Id, otherEvent.Id));
        InvalidCheckInAttemptedDomainEvent domainEvent = AssertDomainEventWasPublished<InvalidCheckInAttemptedDomainEvent>(attendee);
        
        domainEvent.EventId.Should().Be(otherEvent.Id);
    }
    
    [Fact]
    public void CheckIn_ShouldReturnFailure_WhenTicketAlreadyUsed()
    {
        //Arrange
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

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, Faker.Random.String());

        attendee.CheckIn(ticket, @event.Id);

        //Act
        Result result = attendee.CheckIn(ticket, @event.Id);

        //Assert
        result.Error.Should().Be(TicketErrors.DuplicateCheckIn);
    }

    [Fact]
    public void CheckIn_ShouldRaiseDomainEvent_WhenTicketAlreadyUsed()
    {
        //Arrange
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

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, Faker.Random.String());

        attendee.CheckIn(ticket, @event.Id);

        //Act
        attendee.CheckIn(ticket, @event.Id);

        //Assert
        DuplicateCheckInAttemptedDomainEvent domainEvent = AssertDomainEventWasPublished<DuplicateCheckInAttemptedDomainEvent>(attendee);

        domainEvent.Should().NotBe(null);
    }

    [Fact]
    public void CheckIn_ShouldRaiseDomainEvent_WhenSuccessfullyCheckedIn()
    {
        //Arrange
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

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, Faker.Random.String());

        //Act
        attendee.CheckIn(ticket, @event.Id);

        //Assert
        AttendeeCheckedInDomainEvent domainEvent =
            AssertDomainEventWasPublished<AttendeeCheckedInDomainEvent>(attendee);

        domainEvent.AttendeeId.Should().Be(attendee.Id);
    }

    [Fact]
    public void CheckIn_ShouldMarkTicketAsUsed_WhenSuccessfullyCheckedIn()
    {
        //Arrange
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

        var ticket = Ticket.Create(Guid.NewGuid(), attendee, @event, Faker.Random.String());

        //Act
        attendee.CheckIn(ticket, @event.Id);

        //Assert
        TicketUsedDomainEvent domainEvent = AssertDomainEventWasPublished<TicketUsedDomainEvent>(ticket);

        domainEvent.TicketId.Should().Be(ticket.Id);
    }
}
