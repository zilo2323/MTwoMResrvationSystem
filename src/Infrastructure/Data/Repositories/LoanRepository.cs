using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MTwoMResrvationSystem.Infrastructure.Data.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly ApplicationDbContext _context;

    public LoanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Loan?> GetByIdWithAssetAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Loans
            .Include(l => l.Asset)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Loan>> GetActiveLoansAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _context.Loans
            .Include(l => l.Asset)
            .Where(l => l.Status == LoanStatus.Active)
            .ToListAsync(cancellationToken);
        return loans.OrderBy(l => l.DueDate).ToList();
    }

    public void Add(Loan loan)
        => _context.Loans.Add(loan);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
