using MTwoMResrvationSystem.Domain.Entities;

namespace MTwoMResrvationSystem.Application.Common.Interfaces;

public interface IAssetRepository
{
    Task<Asset?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(Asset asset);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
