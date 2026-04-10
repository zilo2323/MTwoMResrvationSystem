using FluentValidation;

namespace MTwoMResrvationSystem.Application.Features.Loans.Commands.CheckoutAsset;

public class CheckoutAssetCommandValidator : AbstractValidator<CheckoutAssetCommand>
{
    public CheckoutAssetCommandValidator()
    {
        RuleFor(x => x.BorrowedBy)
            .NotEmpty().WithMessage("BorrowedBy is required.")
            .MaximumLength(200);

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTimeOffset.UtcNow).WithMessage("DueDate must be in the future.");
    }
}
