using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Evently.Shared.Presentation.Endpoints;

public static class OpenApiExtensions
{
    // Problem statuses ApiResults.Problem can produce for a Result failure.
    // 500 is left out: unexpected failures are not part of an endpoint's contract.
    public static RouteHandlerBuilder ProducesProblems(this RouteHandlerBuilder builder, params int[] statusCodes)
    {
        foreach (int statusCode in statusCodes)
        {
            builder.ProducesProblem(statusCode);
        }

        return builder;
    }
}
