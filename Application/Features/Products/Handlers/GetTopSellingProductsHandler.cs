
using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Products.DTOs;
using Application.Features.Products.Queries;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Products.Handlers
{
	public class GetTopSellingProductsHandler
		: IRequestHandler<GetTopSellingProductsQuery, Result<List<TopProductDto>>>
	{
		private readonly IAppDbContext _context;

		public GetTopSellingProductsHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<List<TopProductDto>>> Handle(GetTopSellingProductsQuery request,CancellationToken cancellationToken)
		{
			var result = await _context.OrderItems
				.Where(i => i.Order.OrderStatus == OrderStatus.Completed)
				.GroupBy(i => i.ProductId)
				.Select(g => new TopProductDto
				{
					ProductId = g.Key,
					TotalQuantity = g.Sum(x => x.Quantity),
					TotalRevenue = g.Sum(x => x.Price * x.Quantity),

					// Fetch product name using the product ID
					Name = _context.Products
						.Where(p => p.Id == g.Key)
						.Select(p => p.Name)
						.FirstOrDefault()!
				})
				.OrderByDescending(x => x.TotalQuantity)
				.Take(request.Top)
				.ToListAsync(cancellationToken);

			// Best Practice: Fetch product names in the same query to avoid N+1 problem
			//var result = await (
			//	from item in _context.OrderItems
			//	where item.Order.OrderStatus == OrderStatus.Completed
			//	group item by item.ProductId into g
			//	join product in _context.Products
			//		on g.Key equals product.Id
			//	select new TopProductDto
			//	{
			//		ProductId = g.Key,
			//		Name = product.Name,
			//		TotalQuantity = g.Sum(x => x.Quantity),
			//		TotalRevenue = g.Sum(x => x.Price * x.Quantity)
			//	})
			//	.OrderByDescending(x => x.TotalQuantity)
			//	.Take(request.Top)
			//	.ToListAsync(cancellationToken);

			return Result<List<TopProductDto>>.Success(result);
		}
	}
}
