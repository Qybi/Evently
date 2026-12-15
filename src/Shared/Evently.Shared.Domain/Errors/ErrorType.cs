namespace Evently.Shared.Domain.Errors;

public enum ErrorType
{
    /// <summary>
    /// Something unexpected went wrong.
    /// </summary>
    Failure = 0,
    /// <summary>
    /// Input Shape | Request is badly formed: missing fields, checked through FluentValidation -> ValidationError
    /// </summary>
    Validation = 1,
    /// <summary>
    /// Business rule | Request format is valid. A domain rule rejects it due to the current state of the entity. e.g. InvalidCheckIn (eventId not matching the ticket.eventId)
    /// </summary>
    Problem = 2,
    /// <summary>
    /// Missing resource | Resource the request asks for does not exist
    /// </summary>
    NotFound = 3,
    /// <summary>
    /// State clash | Request conflicts with something that already exists
    /// </summary>
    Conflict = 4
}
