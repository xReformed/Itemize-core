using Itemize.Core.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Itemize.Api.Features.Auth;

/// <summary>
/// POST /api/auth/logout: ends the web app's cookie session (Identity's built-in endpoints have no
/// logout). Mobile apps sign out by discarding their tokens instead.
/// </summary>
public static class Logout
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/logout", Handle).WithName(nameof(Logout));

    // Deliberately not behind RequireAuthorization: signing out with an expired session should
    // still succeed. The cookie is SameSite=Lax, so other sites can't trigger this for a user.
    private static async Task<NoContent> Handle(SignInManager<AppUser> signIn)
    {
        await signIn.SignOutAsync();
        return TypedResults.NoContent();
    }
}
