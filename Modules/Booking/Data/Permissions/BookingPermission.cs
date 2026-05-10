using System.Security.Claims;

namespace HotelBookingAPI.Modules.Booking.Data.Permissions;

public static class BookingPermission
{
    public const string Manage = "Admin";
    public const string Self = "Customer";

    public static bool CanManage(ClaimsPrincipal user) => user.IsInRole(Manage);

    public static bool OwnsBooking(int bookingUserId, int currentUserId, bool isAdmin) =>
        isAdmin || bookingUserId == currentUserId;
}
