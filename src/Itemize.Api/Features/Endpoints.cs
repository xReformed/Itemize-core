using Itemize.Api.Features.Analytics;
using Itemize.Api.Features.Auth;
using Itemize.Api.Features.Receipts;
using Itemize.Core.Domain;

namespace Itemize.Api.Features;

public static class Endpoints
{
    /// <summary>Every endpoint, under the /api group. Add new feature endpoints here.</summary>
    public static void MapItemizeEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth");
        auth.MapIdentityApi<AppUser>();
        Logout.Map(auth);

        var analytics = api.MapGroup("/analytics").WithTags("Analytics").RequireAuthorization();
        GetSpendSummary.Map(analytics);
        GetSpendingHistory.Map(analytics);
        GetBudgetSummary.Map(analytics);
        GetTopItems.Map(analytics);

        var receipts = api.MapGroup("/receipts").WithTags("Receipts").RequireAuthorization();
        ListReceipts.Map(receipts);
        GetReviewQueue.Map(receipts);
    }
}
