
using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Dashboard.DTOs;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard
{
	public class GetDashboardSummaryHandler: IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryDto>>
	{
		private readonly IAppDbContext _context;	

		public GetDashboardSummaryHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<DashboardSummaryDto>> Handle(GetDashboardSummaryQuery request,CancellationToken cancellationToken)
		{
			var totalOrders = await _context.Orders.CountAsync(cancellationToken);

			//var totalRevenue = await _context.Orders
			//	.Where(o => o.OrderStatus == OrderStatus.Completed)
			//	.SumAsync(o => o.Items.Sum(i => i.Price * i.Quantity), cancellationToken);


			//var totalRevenue = await _context.OrderItems
			//	.Where(i => i.Order.OrderStatus == OrderStatus.Completed)
			//	.Select(i => (decimal?)i.Price * i.Quantity)
			//	.SumAsync(cancellationToken) ?? 0;


			var totalRevenue = await _context.OrderItems
				.Where(i => i.Order.OrderStatus == OrderStatus.Completed)
				.Select(i => (decimal?)i.Price * i.Quantity)
				.SumAsync(cancellationToken) ?? 0;
			var totalProducts = await _context.Products.CountAsync(cancellationToken);

			var totalCategories = await _context.Categories.CountAsync(cancellationToken);

			var dto = new DashboardSummaryDto
			{
				TotalOrders = totalOrders,
				TotalRevenue = totalRevenue,
				TotalProducts = totalProducts,
				TotalCategories = totalCategories
			};

			return Result<DashboardSummaryDto>.Success(dto);
		}
	}

}
