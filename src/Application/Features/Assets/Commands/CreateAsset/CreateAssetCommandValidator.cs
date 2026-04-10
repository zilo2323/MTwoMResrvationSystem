using FluentValidation;

namespace MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;

public class CreateAssetCommandValidator : AbstractValidator<CreateAssetCommand>
{
    public CreateAssetCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(100).WithMessage("SerialNumber must not exceed 100 characters.")
            .When(x => x.SerialNumber is not null);
    }
}
