using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;

namespace MTwoMResrvationSystem.Domain.Entities;

public class Reservation
{
    public int Id { get; private set; }
    public int AssetId { get; private set; }
    public Asset Asset { get; private set; } = null!;
    public string ReservedBy { get; private set; } = string.Empty;
    public DateTimeOffset ReservedAt { get; private set; }
    public DateTimeOffset ReservedFrom { get; private set; }
    public DateTimeOffset ReservedUntil { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Reservation() { } // EF Core

    public static Reservation Create(int assetId, string reservedBy, DateTimeOffset reservedFrom, DateTimeOffset reservedUntil)
    {
        if (reservedUntil <= reservedFrom)
            throw new BusinessRuleException("ReservedUntil must be after ReservedFrom.");

        return new Reservation
        {
            AssetId = assetId,
            ReservedBy = reservedBy,
            ReservedAt = DateTimeOffset.UtcNow,
            ReservedFrom = reservedFrom,
            ReservedUntil = reservedUntil,
            Status = ReservationStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Cancel()
    {
        if (Status != ReservationStatus.Active)
            throw new BusinessRuleException("Only active reservations can be cancelled.");

        Status = ReservationStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
