using MTwoMResrvationSystem.Domain.Enums;
using MTwoMResrvationSystem.Domain.Exceptions;

namespace MTwoMResrvationSystem.Domain.Entities;

public class Asset
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? SerialNumber { get; private set; }
    public string? Description { get; private set; }
    public AssetStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Asset() { } // EF Core

    public static Asset Create(string name, string? serialNumber, string? description)
    {
        return new Asset
        {
            Name = name,
            SerialNumber = serialNumber,
            Description = description,
            Status = AssetStatus.Available,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Checkout()
    {
        if (Status != AssetStatus.Available)
            throw new BusinessRuleException($"Asset '{Name}' is not available for checkout. Current status: {Status}.");

        Status = AssetStatus.Borrowed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Return()
    {
        if (Status != AssetStatus.Borrowed)
            throw new BusinessRuleException($"Asset '{Name}' is not currently borrowed.");

        Status = AssetStatus.Available;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reserve()
    {
        if (Status != AssetStatus.Available)
            throw new BusinessRuleException($"Asset '{Name}' is not available for reservation. Current status: {Status}.");

        Status = AssetStatus.Reserved;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void CancelReservation()
    {
        if (Status != AssetStatus.Reserved)
            throw new BusinessRuleException($"Asset '{Name}' is not currently reserved.");

        Status = AssetStatus.Available;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
