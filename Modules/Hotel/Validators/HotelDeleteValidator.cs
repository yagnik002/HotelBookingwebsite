using FluentValidation;

namespace HotelBookingAPI.Modules.Hotel.Validators;

public class HotelDeleteValidator : AbstractValidator<int>
{
    public HotelDeleteValidator()
    {
        RuleFor(id => id).GreaterThan(0).WithMessage("Hotel id must be positive.");
    }
}
