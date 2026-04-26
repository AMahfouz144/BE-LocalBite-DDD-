using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
	public interface IProductRepository : IGenericRepository<Product>
	{
		Task<List<Product>> GetActiveProductsAsync(CancellationToken cancellationToken);

		Task<List<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken);
	}
}
