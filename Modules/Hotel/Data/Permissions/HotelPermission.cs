using System.Security.Claims;

namespace HotelBookingAPI.Modules.Hotel.Data.Permissions;

/// <summary>
/// Centralized authorization checks for the Hotel module.
/// </summary>
public static class HotelPermission
{
    public const string Manage = "Admin";
    public const string View = "Admin,Customer";

    public static bool CanManage(ClaimsPrincipal user) =>
        user.IsInRole(Manage);
}
