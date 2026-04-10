using MTwoMResrvationSystem.Application.Features.Reservations.Commands.CancelReservation;
using MTwoMResrvationSystem.Application.Features.Reservations.Commands.CreateReservation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MTwoMResrvationSystem.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationsController(ISender sender) => _sender = sender;

    /// <summary>Reserve an available asset for a future period.</summary>
    [HttpPost]
    public async Task<ActionResult<int>> Create([FromBody] CreateReservationCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Create), new { id }, id);
    }

    /// <summary>Cancel an active reservation.</summary>
    [HttpDelete("{reservationId}")]
    public async Task<IActionResult> Cancel(int reservationId, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelReservationCommand(reservationId), cancellationToken);
        return NoContent();
    }
}
