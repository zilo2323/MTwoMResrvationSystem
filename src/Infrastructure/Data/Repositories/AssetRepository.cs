using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MTwoMResrvationSystem.Infrastructure.Data.Repositories;

public class AssetRepository : IAssetRepository
{
    private readonly ApplicationDbContext _context;

    public AssetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Asset?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Assets.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Asset>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Assets.OrderBy(a => a.Name).ToListAsync(cancellationToken);

    public void Add(Asset asset)
        => _context.Assets.Add(asset);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
