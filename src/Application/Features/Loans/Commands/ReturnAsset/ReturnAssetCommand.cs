using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Exceptions;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Loans.Commands.ReturnAsset;

public record ReturnAssetCommand(int LoanId) : IRequest;

public class ReturnAssetCommandHandler : IRequestHandler<ReturnAssetCommand>
{
    private readonly ILoanRepository _loanRepository;

    public ReturnAssetCommandHandler(ILoanRepository loanRepository)
    {
        _loanRepository = loanRepository;
    }

    public async Task Handle(ReturnAssetCommand request, CancellationToken cancellationToken)
    {
        var loan = await _loanRepository.GetByIdWithAssetAsync(request.LoanId, cancellationToken)
            ?? throw new NotFoundException(nameof(Loan), request.LoanId);

        loan.MarkAsReturned();
        loan.Asset.Return();

        await _loanRepository.SaveChangesAsync(cancellationToken);
    }
}
