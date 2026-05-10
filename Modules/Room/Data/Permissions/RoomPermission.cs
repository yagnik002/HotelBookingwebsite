using System.Security.Claims;

namespace HotelBookingAPI.Modules.Room.Data.Permissions;

public static class RoomPermission
{
    public const string Manage = "Admin";
    public const string View = "Admin,Customer";

    public static bool CanManage(ClaimsPrincipal user) => user.IsInRole(Manage);
}
