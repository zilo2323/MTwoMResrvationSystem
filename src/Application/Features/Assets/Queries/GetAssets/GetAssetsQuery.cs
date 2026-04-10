using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Enums;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Assets.Queries.GetAssets;

public record GetAssetsQuery : IRequest<IReadOnlyList<AssetDto>>;

public record AssetDto(int Id, string Name, string? SerialNumber, string? Description, AssetStatus Status, int? ActiveReservationId);

public class GetAssetsQueryHandler : IRequestHandler<GetAssetsQuery, IReadOnlyList<AssetDto>>
{
    private readonly IAssetRepository _assetRepository;
    private readonly IReservationRepository _reservationRepository;

    public GetAssetsQueryHandler(IAssetRepository assetRepository, IReservationRepository reservationRepository)
    {
        _assetRepository = assetRepository;
        _reservationRepository = reservationRepository;
    }

    public async Task<IReadOnlyList<AssetDto>> Handle(GetAssetsQuery request, CancellationToken cancellationToken)
    {
        var assets = await _assetRepository.GetAllAsync(cancellationToken);

        var dtos = new List<AssetDto>();
        foreach (var a in assets)
        {
            int? reservationId = null;
            if (a.Status == AssetStatus.Reserved)
            {
                var reservation = await _reservationRepository.GetActiveByAssetIdAsync(a.Id, cancellationToken);
                reservationId = reservation?.Id;
            }
            dtos.Add(new AssetDto(a.Id, a.Name, a.SerialNumber, a.Description, a.Status, reservationId));
        }

        return dtos;
    }
}
