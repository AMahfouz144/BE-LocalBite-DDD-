using Application.Common;
using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Products.DTOs;
using Application.Features.Products.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Features.Products.Handlers
{
	public class GetProductsHandler
	: IRequestHandler<GetProductsQuery, Result<PagedResult<ProductDto>>>
	{
		private readonly IAppDbContext _context;

		public GetProductsHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<PagedResult<ProductDto>>> Handle(
			GetProductsQuery request,
			CancellationToken cancellationToken)
		{
			var query = _context.Products.AsQueryable();

			//  Search
			if (!string.IsNullOrWhiteSpace(request.Search))
			{
				query = query.Where(x => x.Name.Contains(request.Search));
			}

			//  Filter by Category
			if (request.CategoryId.HasValue)
			{
				query = query.Where(x => x.CategoryId == request.CategoryId.Value);
			}

			//  Total Count
			var totalCount = await query.CountAsync(cancellationToken);

			//  Pagination
			var items = await query
				.OrderBy(x => x.Name)
				.Skip((request.Page - 1) * request.PageSize)
				.Take(request.PageSize)
				.Select(x => new ProductDto
				{
					Id = x.Id,
					Name = x.Name,
					Price = x.Price
				})
				.ToListAsync(cancellationToken);

			return Result<PagedResult<ProductDto>>.Success(new PagedResult<ProductDto>
			{
				Items = items,
				TotalCount = totalCount
			});
		}
	}
}
