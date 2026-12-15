using Evently.Shared.Domain;
using Evently.Shared.Domain.Errors;

namespace Evently.Tests.Shared;

// Read models and integration events are handled by background jobs, not by the command:
// a test waits for their effect instead of reading it right away
public static class Poller
{
    private static readonly Error Timeout = Error.Failure("Poller.Timeout", "The poller has time out");

    public static async Task<Result<T>> WaitAsync<T>(
        TimeSpan timeout,
        Func<Task<Result<T>>> func,
        Func<T, bool>? until = null)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        DateTime endTimeUtc = DateTime.UtcNow.Add(timeout);
        while (DateTime.UtcNow < endTimeUtc && await timer.WaitForNextTickAsync())
        {
            Result<T> result = await func();

            if (result.IsSuccess && (until is null || until(result.Value)))
            {
                return result;
            }
        }

        return Result.Failure<T>(Timeout);
    }
}
