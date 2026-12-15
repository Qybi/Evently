using AwesomeAssertions;
using Evently.Modules.Attendance.Application.EventStatistics.Queries.GetEventStatistics;
using Evently.Modules.Attendance.Application.EventStatistics.ViewModels;
using Evently.Modules.Attendance.Application.Events.Commands.CreateEvent;
using Evently.Modules.Attendance.Domain.Events.Errors;
using Evently.Shared.Domain;
using Evently.Tests.Modules.Attendance.IntegrationTests.Abstractions;
using Evently.Tests.Shared;

namespace Evently.Tests.Modules.Attendance.IntegrationTests.EventStatistics;

public class GetEventStatisticsTests : BaseIntegrationTest
{
    public GetEventStatisticsTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Should_ReturnFailure_WhenEventStatisticsDoesNotExist()
    {
        // Arrange
        var query = new GetEventStatisticsQuery(Guid.NewGuid());

        // Act
        Result<GetEventStatisticsViewModel> result = await SendQuery<GetEventStatisticsQuery, GetEventStatisticsViewModel>(query);

        // Assert
        result.Error.Should().Be(EventErrors.NotFound(query.EventId));
    }

    [Fact]
    public async Task Should_ReturnEventStatistics_WhenEventHasTicketsSold()
    {
        // Arrange
        var createEventCommand = new CreateEventCommand(
            Guid.NewGuid(),
            Faker.Music.Genre(),
            Faker.Lorem.Sentence(),
            Faker.Address.StreetAddress(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(1).AddHours(3));

        Result createEventResult = await SendCommand(createEventCommand);
        createEventResult.IsSuccess.Should().BeTrue();

        Guid eventId = createEventCommand.EventId;
        Guid firstAttendeeId = await CreateAttendeeAsync(Guid.NewGuid());
        Guid secondAttendeeId = await CreateAttendeeAsync(Guid.NewGuid());
        await CreateTicketAsync(Guid.NewGuid(), firstAttendeeId, eventId);
        await CreateTicketAsync(Guid.NewGuid(), secondAttendeeId, eventId);

        var query = new GetEventStatisticsQuery(eventId);

        // Act: the statistics are projected by the outbox job, so wait until both tickets are counted
        Result<GetEventStatisticsViewModel> result = await Poller.WaitAsync(
            TimeSpan.FromSeconds(35),
            () => SendQuery<GetEventStatisticsQuery, GetEventStatisticsViewModel>(query),
            statistics => statistics.TicketsSold == 2);

        // Assert
        result.IsSuccess.Should().BeTrue();

        GetEventStatisticsViewModel statistics = result.Value;
        statistics.EventId.Should().Be(eventId);
        statistics.Title.Should().Be(createEventCommand.Title);
        statistics.Description.Should().Be(createEventCommand.Description);
        statistics.Location.Should().Be(createEventCommand.Location);
        // MongoDB stores dates with millisecond precision
        statistics.StartsAtUtc.Should().BeCloseTo(createEventCommand.StartsAtUtc, TimeSpan.FromMilliseconds(1));
        statistics.EndsAtUtc.Should().BeCloseTo(createEventCommand.EndsAtUtc!.Value, TimeSpan.FromMilliseconds(1));
        statistics.TicketsSold.Should().Be(2);
        statistics.AttendeesCheckedIn.Should().Be(0);
        statistics.DuplicateCheckInTickets.Should().BeEmpty();
        statistics.InvalidCheckInTickets.Should().BeEmpty();
    }
}
