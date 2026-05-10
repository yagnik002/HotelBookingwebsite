using FluentValidation;

namespace HotelBookingAPI.Modules.Booking.Validators;

public class BookingCreateValidator : AbstractValidator<BookingCreateDto>
{
    public BookingCreateValidator()
    {
        RuleFor(x => x.RoomId).GreaterThan(0);
        RuleFor(x => x.NumberOfGuests).InclusiveBetween(1, 20);
        RuleFor(x => x.CheckInDate).LessThan(x => x.CheckOutDate)
            .WithMessage("Check-in date must be before check-out date.");
        RuleFor(x => x.CheckInDate).GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Check-in date cannot be in the past.");
    }
}
