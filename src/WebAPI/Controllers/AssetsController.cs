using MTwoMResrvationSystem.Application.Features.Assets.Commands.CreateAsset;
using MTwoMResrvationSystem.Application.Features.Assets.Queries.GetAssets;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MTwoMResrvationSystem.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly ISender _sender;

    public AssetsController(ISender sender) => _sender = sender;

    /// <summary>Get all assets with their current status.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssetDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetAssetsQuery(), cancellationToken));

    /// <summary>Create a new asset.</summary>
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateAssetCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id }, id);
    }
}
