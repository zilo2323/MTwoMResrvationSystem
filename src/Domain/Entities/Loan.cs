using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;

namespace MTwoMResrvationSystem.Domain.Entities;

public class Loan
{
    public int Id { get; private set; }
    public int AssetId { get; private set; }
    public Asset Asset { get; private set; } = null!;
    public string BorrowedBy { get; private set; } = string.Empty;
    public DateTimeOffset BorrowedAt { get; private set; }
    public DateTimeOffset DueDate { get; private set; }
    public DateTimeOffset? ReturnedAt { get; private set; }
    public LoanStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Loan() { } // EF Core

    public static Loan Create(int assetId, string borrowedBy, DateTimeOffset dueDate)
    {
        return new Loan
        {
            AssetId = assetId,
            BorrowedBy = borrowedBy,
            BorrowedAt = DateTimeOffset.UtcNow,
            DueDate = dueDate,
            Status = LoanStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void MarkAsReturned()
    {
        if (Status != LoanStatus.Active)
            throw new BusinessRuleException("Loan is not active and cannot be returned.");

        Status = LoanStatus.Returned;
        ReturnedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
