using System.Security.Claims;
using Evently.Shared.Infrastructure.Authentication;
using Evently.Shared.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Evently.Modules.Users.Presentation.Users.Endpoints;

internal sealed class GetUserPermissions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/permissions",
                (ClaimsPrincipal claims) =>
                    Results.Ok(new PermissionsResponse(claims.GetPermissions().Order().ToArray())))
            .RequireAuthorization()
            .WithName("GetUserPermissions")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<PermissionsResponse>()
            .WithTags(Tags.Users);
    }

    internal sealed record PermissionsResponse(IReadOnlyCollection<string> Permissions);
}
