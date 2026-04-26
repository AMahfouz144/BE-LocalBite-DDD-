using Domain;


namespace Application.Abstractions
{
	public interface ICategoryRepository : IGenericRepository<Category>
	{
		Task<List<Category>> GetActiveCategoriesAsync(CancellationToken cancellationToken);
	}
}
