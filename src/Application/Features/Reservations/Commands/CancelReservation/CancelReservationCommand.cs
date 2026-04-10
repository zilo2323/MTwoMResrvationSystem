using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MTwoMResrvationSystem.Domain.Exceptions;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Reservations.Commands.CancelReservation;

public record CancelReservationCommand(int ReservationId) : IRequest;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly IReservationRepository _reservationRepository;

    public CancelReservationCommandHandler(IReservationRepository reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByIdWithAssetAsync(request.ReservationId, cancellationToken)
            ?? throw new NotFoundException(nameof(Reservation), request.ReservationId);

        reservation.Cancel();
        reservation.Asset.CancelReservation();

        await _reservationRepository.SaveChangesAsync(cancellationToken);
    }
}
