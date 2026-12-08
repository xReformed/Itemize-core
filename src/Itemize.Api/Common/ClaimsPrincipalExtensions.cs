using System.Security.Claims;

namespace Itemize.Api.Common;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The logged-in user's id. Only call from endpoints that require authorization.</summary>
    public static Guid GetUserId(this ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("This endpoint requires a logged-in user."));
}
