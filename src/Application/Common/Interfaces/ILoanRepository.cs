using MTwoMResrvationSystem.Domain.Entities;

namespace MTwoMResrvationSystem.Application.Common.Interfaces;

public interface ILoanRepository
{
    Task<Loan?> GetByIdWithAssetAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Loan>> GetActiveLoansAsync(CancellationToken cancellationToken = default);
    void Add(Loan loan);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
