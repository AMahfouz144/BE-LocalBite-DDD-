using Application.Features.Dashboard;
using Application.Features.Dashboard.Queries;
using Application.Features.Products.Queries;
using BE_LocalBite.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BE_LocalBite.Controllers
{

	[ApiController]
	[Route("api/[controller]")]
	
	public class DashboardController (IMediator _mediator): ControllerBase
	{
		[HttpGet("dashboard/summary")]
		public async Task<IActionResult> GetSummary()
		{
			var result = await _mediator.Send(new GetDashboardSummaryQuery());

			return result.ToActionResult();
		}
		[HttpGet("dashboard/top-products")]
		public async Task<IActionResult> GetTopProducts([FromQuery] int top = 5)
		{
			var result = await _mediator.Send(new GetTopSellingProductsQuery(top));

			return result.ToActionResult();
		}
		[HttpGet("dashboard/orders-per-day")]
		public async Task<IActionResult> GetOrdersPerDay([FromQuery] DateTime from,[FromQuery] DateTime to)
		{
			var result = await _mediator.Send(
				new GetOrdersPerDayQuery(from, to));
			return result.ToActionResult();
		}
	}
}
