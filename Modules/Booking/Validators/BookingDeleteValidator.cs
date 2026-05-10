using FluentValidation;

namespace HotelBookingAPI.Modules.Booking.Validators;

public class BookingDeleteValidator : AbstractValidator<int>
{
    public BookingDeleteValidator()
    {
        RuleFor(id => id).GreaterThan(0).WithMessage("Booking id must be positive.");
    }
}
