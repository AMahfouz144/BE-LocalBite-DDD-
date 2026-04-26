using Application.Features.Reservations;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{
	[ApiController]
	[Route("api/reservations")]
	public class ReservationController : ControllerBase
	{
		private readonly IMediator _mediator;

		public ReservationController(IMediator mediator)
		{
			_mediator = mediator;
		}
		[HttpPost("reservations")]
		public async Task<IActionResult> CreateReservation(CreateReservationCommand command)
		{
			var result = await _mediator.Send(command);

			return result.ToActionResult();
		}
		[HttpGet("tables/available")]
		public async Task<IActionResult> GetAvailableTables([FromQuery] GetAvailableTablesQuery query)
		{
			var result = await _mediator.Send(query);

			return result.ToActionResult();
		}
	}
}
