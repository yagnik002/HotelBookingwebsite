using FluentValidation;

namespace HotelBookingAPI.Modules.Room.Validators;

public abstract class RoomValidator<T> : AbstractValidator<T> where T : RoomCreateDto
{
    protected RoomValidator()
    {
        RuleFor(x => x.HotelId).GreaterThan(0);
        RuleFor(x => x.RoomNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RoomType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PricePerNight).GreaterThan(0);
        RuleFor(x => x.MaxOccupancy).InclusiveBetween(1, 20);
    }
}
