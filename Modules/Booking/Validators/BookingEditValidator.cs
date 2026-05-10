using FluentValidation;

namespace HotelBookingAPI.Modules.Booking.Validators;

public class BookingEditValidator : AbstractValidator<BookingEditDto>
{
    public BookingEditValidator()
    {
        When(x => x.NumberOfGuests.HasValue, () =>
            RuleFor(x => x.NumberOfGuests!.Value).InclusiveBetween(1, 20));

        When(x => x.CheckInDate.HasValue && x.CheckOutDate.HasValue, () =>
            RuleFor(x => x.CheckInDate!.Value).LessThan(x => x.CheckOutDate!.Value));
    }
}
