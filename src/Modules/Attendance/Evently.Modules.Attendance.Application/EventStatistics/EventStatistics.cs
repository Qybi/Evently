namespace Evently.Modules.Attendance.Application.EventStatistics;

// Read model (materialized view) for the event statistics endpoint, stored as a document in MongoDB.
// It is written only by the handlers in Application/EventStatistics/Projections and has no business rules:
// the storage mapping (_id = EventId) lives in Infrastructure/DocumentDb/EventStatisticsClassMap.
public sealed class EventStatistics
{
    private EventStatistics()
    {
    }

    public Guid EventId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string Location { get; set; }

    public DateTime StartsAtUtc { get; set; }

    public DateTime? EndsAtUtc { get; set; }

    public int TicketsSold { get; set; }

    public int AttendeesCheckedIn { get; set; }

    public List<TicketModel> DuplicateCheckInTickets { get; set; } = [];

    public List<TicketModel> InvalidCheckInTickets { get; set; } = [];

    public static EventStatistics Create(
        Guid id,
        string title,
        string description,
        string location,
        DateTime startsAtUtc,
        DateTime? endsAtUtc)
    {
        return new EventStatistics
        {
            EventId = id,
            Title = title,
            Description = description,
            Location = location,
            StartsAtUtc = startsAtUtc,
            EndsAtUtc = endsAtUtc,
            TicketsSold = 0,
            AttendeesCheckedIn = 0,
            DuplicateCheckInTickets = [],
            InvalidCheckInTickets = []
        };
    }
}
