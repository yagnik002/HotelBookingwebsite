using FluentValidation;

namespace HotelBookingAPI.Modules.Review.Validators;

public class ReviewDeleteValidator : AbstractValidator<int>
{
    public ReviewDeleteValidator()
    {
        RuleFor(id => id).GreaterThan(0).WithMessage("Review id must be positive.");
    }
}
