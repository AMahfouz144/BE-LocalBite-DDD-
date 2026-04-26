using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
	{
		public CategoryRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<List<Category>> GetActiveCategoriesAsync(CancellationToken cancellationToken)
		{
			return await _context.Categories
				.Where(c => c.IsActive)
				.ToListAsync(cancellationToken);
		}
	}
}