using Application.Features.Menus.Queries;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{
 [ApiController]
 [Route("api/[controller]")]
	public class MenuController: ControllerBase
	{
		private readonly IMediator _mediator;

		public MenuController(IMediator mediator)
		{
			_mediator = mediator;
		}
		[HttpGet("menu")]
		public async Task<IActionResult> GetMenu()
		{
			var result = await _mediator.Send(new GetMenuQuery());

			return result.ToActionResult();
		}
	}
}
