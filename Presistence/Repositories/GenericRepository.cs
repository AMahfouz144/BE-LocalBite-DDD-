using Application.Abstractions;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using System.Linq.Expressions;

namespace Persistence.Repositories
{
	public class GenericRepository<T> : IGenericRepository<T> where T : class
	{
		protected readonly AppDbContext _context;
		protected readonly DbSet<T> _dbSet;

		public GenericRepository(AppDbContext context)
		{
			_context = context;
			_dbSet = _context.Set<T>();
		}

		// Create
		public async Task AddAsync(T entity, CancellationToken cancellationToken=default)
		{
			await _dbSet.AddAsync(entity, cancellationToken);
		}

		public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken=default)
		{
			await _dbSet.AddRangeAsync(entities, cancellationToken);
		}

		// Read
		public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
		{
			return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
		}

		public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken)
		{
			return await _dbSet.ToListAsync(cancellationToken);
		}

		public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
		{
			return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
		}

		public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
		{
			return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
		}

		public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
		{
			return await _dbSet.AnyAsync(predicate, cancellationToken);
		}

		// Delete
		public void Remove(T entity)
		{
			_dbSet.Remove(entity);
		}

		public void RemoveRange(IEnumerable<T> entities)
		{
			_dbSet.RemoveRange(entities);
		}

		// Count
		public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate, CancellationToken cancellationToken)
		{
			return predicate == null
				? await _dbSet.CountAsync(cancellationToken)
				: await _dbSet.CountAsync(predicate, cancellationToken);
		}
	}
}