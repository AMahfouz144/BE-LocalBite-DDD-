using Application.Features.Tables;
using Application.Features.Tables.Commands;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{
   [ApiController]
   [Route("api/[controller]")]

	public class TableController (IMediator _mediator):ControllerBase 
	{
		[HttpPost("tables")]
		public async Task<IActionResult> CreateTable(CreateTableCommand command)
		{
			var result = await _mediator.Send(command);
			return result.ToActionResult();
		}
		[HttpPatch("tables/{id}/capacity")]
		public async Task<IActionResult> UpdateCapacity(Guid id, UpdateTableCapacityCommand command)
		{
			var updated = command with { TableId = id };

			var result = await _mediator.Send(updated);

			return result.ToActionResult();
		}
		[HttpPatch("tables/{id}/status")]
		public async Task<IActionResult> ChangeStatus(Guid id, ChangeTableStatusCommand command)
		{
			var updated = command with { TableId = id };

			var result = await _mediator.Send(updated);

			return result.ToActionResult();
		}
	}
}
