using Domain;

namespace Application.Abstractions
{
	public interface ITableRepository : IGenericRepository<Table>
	{
		Task<List<Table>> GetAvailableTablesAsync(CancellationToken cancellationToken);
	}
}
