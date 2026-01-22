using Library.Application.Common.Models;
using Library.Application.Reservations;
using Library.Application.Reservations.Commands;
using Library.Application.Reservations.Queries;
using Library.Domain.Reservations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize] // any authenticated user can list; filtering is client-side/role-based.
    public async Task<ActionResult<PagedResult<ReservationDto>>> List([FromQuery] string? memberUserId, [FromQuery] Guid? bookId, [FromQuery] ReservationStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await sender.Send(new GetReservationsQuery(memberUserId, bookId, status, page, pageSize)));

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ReservationDto>> Create([FromBody] CreateReservationCommand command)
        => Ok(await sender.Send(command));

    [HttpDelete("{reservationId:guid}")]
    [Authorize]
    public async Task<ActionResult> Cancel(Guid reservationId)
    {
        await sender.Send(new CancelReservationCommand(reservationId));
        return NoContent();
    }
}
