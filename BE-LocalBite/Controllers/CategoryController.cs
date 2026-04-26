using Application.Features.Categories;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CategoryController : ControllerBase
	{
		private readonly IMediator _mediator;

		public CategoryController(IMediator mediator)
		{
			_mediator = mediator;
		}

		[HttpPost("categories")]
		public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
		{
			var result = await _mediator.Send(command);

			return result.ToActionResult();
		}
	}
}
