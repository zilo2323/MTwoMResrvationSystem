namespace MTwoMResrvationSystem.BlazorUI.Models;

public enum AssetStatus { Available, Borrowed, Reserved }

public record AssetDto(int Id, string Name, string? SerialNumber, string? Description, AssetStatus Status, int? ActiveReservationId);

public class CreateReservationRequest
{
    public int AssetId { get; set; }
    public string ReservedBy { get; set; } = "";
    public DateTimeOffset ReservedFrom { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ReservedUntil { get; set; } = DateTimeOffset.UtcNow.AddDays(7);
}

public class CreateAssetRequest
{
    public string Name { get; set; } = "";
    public string? SerialNumber { get; set; }
    public string? Description { get; set; }
}

public record ActiveLoanDto(
    int LoanId,
    int AssetId,
    string AssetName,
    string? AssetSerialNumber,
    string BorrowedBy,
    DateTimeOffset BorrowedAt,
    DateTimeOffset DueDate,
    bool IsOverdue);

public class CheckoutRequest
{
    public int AssetId { get; set; }
    public string BorrowedBy { get; set; } = "";
    public DateTimeOffset DueDate { get; set; } = DateTimeOffset.UtcNow.AddDays(7);
}
