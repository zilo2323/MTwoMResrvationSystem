using FluentValidation;

namespace MTwoMResrvationSystem.Application.Features.Reservations.Commands.CreateReservation;

public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleFor(x => x.ReservedBy)
            .NotEmpty().WithMessage("ReservedBy is required.")
            .MaximumLength(200);

        RuleFor(x => x.ReservedFrom)
            .GreaterThanOrEqualTo(DateTimeOffset.UtcNow).WithMessage("ReservedFrom must be now or in the future.");

        RuleFor(x => x.ReservedUntil)
            .GreaterThan(x => x.ReservedFrom).WithMessage("ReservedUntil must be after ReservedFrom.");
    }
}
