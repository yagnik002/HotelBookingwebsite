using FluentValidation;

namespace HotelBookingAPI.Modules.Review.Validators;

public class ReviewEditValidator : AbstractValidator<ReviewEditDto>
{
    public ReviewEditValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(2000);
    }
}
