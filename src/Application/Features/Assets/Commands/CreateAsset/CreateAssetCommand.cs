using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Domain.Entities;
using MediatR;

namespace MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;

public record CreateAssetCommand(string Name, string? SerialNumber, string? Description) : IRequest<int>;

public class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, int>
{
    private readonly IAssetRepository _assetRepository;

    public CreateAssetCommandHandler(IAssetRepository assetRepository) 
        => _assetRepository = assetRepository;

    public async Task<int> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = Asset.Create(request.Name, request.SerialNumber, request.Description);
        _assetRepository.Add(asset);

        await _assetRepository.SaveChangesAsync(cancellationToken);

        return asset.Id;
    }
}
