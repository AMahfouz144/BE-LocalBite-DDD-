
using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Dashboard.DTOs;
using Application.Features.Dashboard.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard.Handlers
{
	public class GetOrdersPerDayHandler
		: IRequestHandler<GetOrdersPerDayQuery, Result<List<OrdersPerDayDto>>>
	{
		private readonly IAppDbContext _context;

		public GetOrdersPerDayHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<List<OrdersPerDayDto>>> Handle(GetOrdersPerDayQuery request,CancellationToken cancellationToken)
		{
			var result = await (
				from order in _context.Orders
				where order.OrderStatus == OrderStatus.Completed
					  && order.CreatedAt >= request.From
					  && order.CreatedAt <= request.To
				join item in _context.OrderItems
					on order.Id equals item.OrderId
				group item by order.CreatedAt.Date into g //  group item by EF.Functions.DateDiffDay(DateTime.MinValue, order.CreatedAt)
				select new OrdersPerDayDto
				{
					Date = g.Key,
					TotalOrders = g.Select(x => x.OrderId).Distinct().Count(),
					TotalRevenue = g.Sum(x => x.Price * x.Quantity)
				})
				.OrderBy(x => x.Date)
				.ToListAsync(cancellationToken);

			return Result<List<OrdersPerDayDto>>.Success(result);
		}
	}
}
