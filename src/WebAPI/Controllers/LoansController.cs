using MTwoMResrvationSystem.Application.Features.Loans.Commands.CheckoutAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Commands.ReturnAsset;
using MTwoMResrvationSystem.Application.Features.Loans.Queries.GetActiveLoans;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MTwoMResrvationSystem.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ISender _sender;

    public LoansController(ISender sender) => _sender = sender;

    /// <summary>Get all currently active loans (optionally showing overdue ones).</summary>
    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<ActiveLoanDto>>> GetActive(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new GetActiveLoansQuery(), cancellationToken));

    /// <summary>Checkout (borrow) an asset.</summary>
    [HttpPost("checkout")]
    public async Task<ActionResult<int>> Checkout([FromBody] CheckoutAssetCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetActive), new { id }, id);
    }

    /// <summary>Return a borrowed asset.</summary>
    [HttpPost("{loanId}/return")]
    public async Task<IActionResult> Return(int loanId, CancellationToken cancellationToken)
    {
        await _sender.Send(new ReturnAssetCommand(loanId), cancellationToken);
        return NoContent();
    }
}
