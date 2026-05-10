using System.Security.Claims;

namespace HotelBookingAPI.Modules.Review.Data.Permissions;

public static class ReviewPermission
{
    public const string Manage = "Admin";

    public static bool CanDelete(ClaimsPrincipal user, int reviewUserId, int currentUserId) =>
        user.IsInRole(Manage) || reviewUserId == currentUserId;
}
