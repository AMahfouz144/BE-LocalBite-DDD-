using Application.Common;
using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Orders.DTOs;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Orders.Handlers
{
	public class GetOrdersHandler: IRequestHandler<GetOrdersQuery, Result<PaginatedResult<OrderListDto>>>
	{
		private readonly IAppDbContext _context;

		public GetOrdersHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<PaginatedResult<OrderListDto>>> Handle(
			GetOrdersQuery request,
			CancellationToken cancellationToken)
		{
			var query = _context.Orders.AsQueryable();

			//  Filtering
			if (!string.IsNullOrWhiteSpace(request.Status))
			{
				query = query.Where(o => o.OrderStatus.ToString() == request.Status);
			}
			//if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<OrderStatus>(request.Status, true, out var status))
			//{
			//	query = query.Where(o => o.OrderStatus == status);
			//}

			// Count Pagination
			var totalCount = await query.CountAsync(cancellationToken);

			// Pagination
			var items = await query
				.OrderByDescending(o => o.CreatedAt)
				.Skip((request.PageNumber - 1) * request.PageSize)
				.Take(request.PageSize)
				.Select(o => new OrderListDto
				{
					Id = o.Id,
					TotalPrice = o.Items.Sum(i => i.Price * i.Quantity),
					Status = o.OrderStatus.ToString()
				})
				.ToListAsync(cancellationToken);

			var result = new PaginatedResult<OrderListDto>
			{
				Items = items,
				TotalCount = totalCount,
				PageNumber = request.PageNumber,
				PageSize = request.PageSize
			};

			return Result<PaginatedResult<OrderListDto>>.Success(result);
		}
	}
}
