using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class ProductRepository : GenericRepository<Product>, IProductRepository
	{
		public ProductRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<List<Product>> GetActiveProductsAsync(CancellationToken cancellationToken)
		{
			return await _context.Products
				.Where(p => p.IsActive)
				.ToListAsync(cancellationToken);
		}

		public async Task<List<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken)
		{
			return await _context.Products
				.Where(p => p.CategoryId == categoryId)
				.ToListAsync(cancellationToken);
		}
	}
}