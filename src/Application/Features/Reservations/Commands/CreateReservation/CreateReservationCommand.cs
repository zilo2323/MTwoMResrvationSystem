using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Exceptions;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Reservations.Commands.CreateReservation;

public record CreateReservationCommand(
    int AssetId,
    string ReservedBy,
    DateTimeOffset ReservedFrom,
    DateTimeOffset ReservedUntil) : IRequest<int>;

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, int>
{
    private readonly IAssetRepository _assetRepository;
    private readonly IReservationRepository _reservationRepository;

    public CreateReservationCommandHandler(IAssetRepository assetRepository, IReservationRepository reservationRepository)
    {
        _assetRepository = assetRepository;
        _reservationRepository = reservationRepository;
    }

    public async Task<int> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var asset = await _assetRepository.GetByIdAsync(request.AssetId, cancellationToken)
            ?? throw new NotFoundException(nameof(Asset), request.AssetId);

        asset.Reserve();

        var reservation = Reservation.Create(asset.Id, request.ReservedBy, request.ReservedFrom, request.ReservedUntil);
        _reservationRepository.Add(reservation);

        await _reservationRepository.SaveChangesAsync(cancellationToken);
        return reservation.Id;
    }
}
