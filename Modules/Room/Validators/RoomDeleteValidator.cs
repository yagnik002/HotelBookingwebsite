using FluentValidation;

namespace HotelBookingAPI.Modules.Room.Validators;

public class RoomDeleteValidator : AbstractValidator<int>
{
    public RoomDeleteValidator()
    {
        RuleFor(id => id).GreaterThan(0).WithMessage("Room id must be positive.");
    }
}
