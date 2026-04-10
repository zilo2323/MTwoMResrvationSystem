using MTwoMResrvationSystem.Application.Common.Interfaces;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Loans.Queries.GetActiveLoans;

public record GetActiveLoansQuery : IRequest<IReadOnlyList<ActiveLoanDto>>;

public record ActiveLoanDto(
    int LoanId,
    int AssetId,
    string AssetName,
    string? AssetSerialNumber,
    string BorrowedBy,
    DateTimeOffset BorrowedAt,
    DateTimeOffset DueDate,
    bool IsOverdue);

public class GetActiveLoansQueryHandler : IRequestHandler<GetActiveLoansQuery, IReadOnlyList<ActiveLoanDto>>
{
    private readonly ILoanRepository _loanRepository;

    public GetActiveLoansQueryHandler(ILoanRepository loanRepository)
    {
        _loanRepository = loanRepository;
    }

    public async Task<IReadOnlyList<ActiveLoanDto>> Handle(GetActiveLoansQuery request, CancellationToken cancellationToken)
    {
        var loans = await _loanRepository.GetActiveLoansAsync(cancellationToken);

        return loans.Select(l => new ActiveLoanDto(
            l.Id,
            l.AssetId,
            l.Asset.Name,
            l.Asset.SerialNumber,
            l.BorrowedBy,
            l.BorrowedAt,
            l.DueDate,
            l.DueDate < DateTimeOffset.UtcNow
        )).ToList();
    }
}
