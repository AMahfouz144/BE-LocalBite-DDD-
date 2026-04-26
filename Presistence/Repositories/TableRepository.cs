using Application.Abstractions;
using Domain;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class TableRepository : GenericRepository<Table>, ITableRepository
	{
		public TableRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<List<Table>> GetAvailableTablesAsync(CancellationToken cancellationToken)
		{
			return await _context.Tables
				.Where(t => t.Status == TableStatus.Available)
				.ToListAsync(cancellationToken);
		}
	}
}