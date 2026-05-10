using FluentValidation;

namespace HotelBookingAPI.Modules.Hotel.Validators;

/// <summary>
/// Shared validation rules used by Create and Edit validators.
/// </summary>
public abstract class HotelValidator<T> : AbstractValidator<T> where T : HotelCreateDto
{
    protected HotelValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PinCode).NotEmpty().Matches(@"^\d{6}$").WithMessage("PinCode must be a 6-digit Indian PIN.");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.StarRating).InclusiveBetween(0, 5);
    }
}
