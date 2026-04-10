using MTwoMResrvationSystem.Domain.Entities;

namespace MTwoMResrvationSystem.Application.Common.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdWithAssetAsync(int id, CancellationToken cancellationToken = default);
    Task<Reservation?> GetActiveByAssetIdAsync(int assetId, CancellationToken cancellationToken = default);
    void Add(Reservation reservation);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
