using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Menus.DTOs;
using Application.Features.Menus.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Menus.Handlers
{
	public class GetMenuHandler: IRequestHandler<GetMenuQuery, Result<List<MenuDto>>>
	{
		private readonly IAppDbContext _context;
		public GetMenuHandler(IAppDbContext context)
		{
			_context = context;
		}
		public async Task<Result<List<MenuDto>>> Handle(GetMenuQuery request,CancellationToken cancellationToken)
		{
			var result = await _context.Categories
				.Where(c => c.IsActive)
				.Select(c => new MenuDto
				{
					CategoryId = c.Id,
					CategoryName = c.Name,

					Products = _context.Products
						.Where(p => p.CategoryId == c.Id && p.IsActive)
						.Select(p => new ProductDto
						{
							Id = p.Id,
							Name = p.Name,
							Price = p.Price,
							ImageUrl = p.ImageUrl
						}).ToList()
				})
				.ToListAsync(cancellationToken);

			return Result<List<MenuDto>>.Success(result);
		}
	}
}
