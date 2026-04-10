using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MTwoMResrvationSystem.Infrastructure.Data.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;

    public ReservationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdWithAssetAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Reservations
            .Include(r => r.Asset)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<Reservation?> GetActiveByAssetIdAsync(int assetId, CancellationToken cancellationToken = default)
        => await _context.Reservations
            .Where(r => r.AssetId == assetId && r.Status == Domain.Enums.ReservationStatus.Active)
            .FirstOrDefaultAsync(cancellationToken);

    public void Add(Reservation reservation)
        => _context.Reservations.Add(reservation);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}
