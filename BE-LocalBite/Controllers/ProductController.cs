using Application.Features.Products.Commands;
using Application.Features.Products.DTOs;
using Application.Features.Products.Queries;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductController : ControllerBase	
	{
		private readonly IMediator _mediator;

		public ProductController(IMediator mediator)
		{
			_mediator = mediator;
		}

		
		[HttpPost("products")]
		public async Task<IActionResult> CreateProduct([FromForm]CreateProductCommand command)
		{
			var result = await _mediator.Send(command);
			return result.ToActionResult();
		}
		[HttpPut("products/{id}")]
		public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductCommand command)
		{
			var updated = command with { Id = id };

			var result = await _mediator.Send(updated);

			return result.ToActionResult();
		}

		[HttpPatch("products/{id}/price")]
		public async Task<IActionResult> ChangePrice(Guid id, ChangeProductPriceCommand command)
		{
			var updated = command with { ProductId = id };

			var result = await _mediator.Send(updated);

			return result.ToActionResult();
		}
		[HttpGet("products")]
		public async Task<IActionResult> GetProducts([FromQuery] GetProductsQuery query)
		{
			var result = await _mediator.Send(query);

			return result.ToActionResult();
		}
		
	}
}
