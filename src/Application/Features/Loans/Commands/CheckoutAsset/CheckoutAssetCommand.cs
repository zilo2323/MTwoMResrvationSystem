using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Exceptions;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Loans.Commands.CheckoutAsset;

public record CheckoutAssetCommand(int AssetId, string BorrowedBy, DateTimeOffset DueDate) : IRequest<int>;

public class CheckoutAssetCommandHandler : IRequestHandler<CheckoutAssetCommand, int>
{
    private readonly IAssetRepository _assetRepository;
    private readonly ILoanRepository _loanRepository;

    public CheckoutAssetCommandHandler(IAssetRepository assetRepository, ILoanRepository loanRepository)
    {
        _assetRepository = assetRepository;
        _loanRepository = loanRepository;
    }

    public async Task<int> Handle(CheckoutAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await _assetRepository.GetByIdAsync(request.AssetId, cancellationToken)
            ?? throw new NotFoundException(nameof(Asset), request.AssetId);

        asset.Checkout();

        var loan = Loan.Create(asset.Id, request.BorrowedBy, request.DueDate);
        _loanRepository.Add(loan);

        await _loanRepository.SaveChangesAsync(cancellationToken);
        return loan.Id;
    }
}
