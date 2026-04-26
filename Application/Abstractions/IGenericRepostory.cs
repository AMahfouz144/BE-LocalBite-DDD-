using System.Linq.Expressions;

namespace Application.Abstractions
{
	public interface IGenericRepository { }
	public interface IGenericRepository<T> where T : class
	{
		// Create
		Task AddAsync(T entity, CancellationToken cancellationToken=default);
		Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken=default);

		// Read
		Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken=default);
		Task<List<T>> GetAllAsync(CancellationToken cancellationToken=default);
		Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken=default);
		Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken=default);
		Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken=default);

		// Delete
		void Remove(T entity);
		void RemoveRange(IEnumerable<T> entities);

		// Count
		Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
	//	Task GetAsync(Func<object, bool> value);
	}

	#region Old version
	//public interface IGenericRepository<T> : IGenericRepository where T : class, IEntity<T>
	//{
	// Create
	//		Task AddAsync(T entity);
	//		//Task<T> AddAsync(T entity);
	//		Task AddRangeAsync(List<T> entities);

	//		// Read
	//		Task<T> GetByIdAsync(object id);
	//		Task<IEnumerable<T>> GetAsync();
	//		Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> expression);
	//		Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
	//		Task<bool> AnyAsync(Expression<Func<T, bool>> expression);

	//		// Update
	//		void Update(T entity);
	//		Task UpdateAsync(T entity);
	//		void UpdateRange(List<T> entities);

	//		// Delete
	//		void Remove(T entity);
	//		void RemoveRange(List<T> entities);

	//		// Tracking control
	//		IQueryable<T> AsQueryable();
	//		IQueryable<T> AsNoTracking();

	//		// Paging
	//		Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
	//			Expression<Func<T, bool>>? filter,
	//			Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
	//			int pageIndex,
	//			int pageSize,
	//			bool asNoTracking = true);

	//		// Count
	//		Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
	//}
	#endregion


}
