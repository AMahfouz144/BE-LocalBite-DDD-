using Application.Abstractions;
using Domain.Common;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Persistence.Context;

namespace Persistence
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly AppDbContext _context;

		public UnitOfWork(AppDbContext context)
		{
			_context = context;
		}
		public void Dispose()
		{
		 _context.Dispose();
		 //GC.SuppressFinalize(this);
		}
		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
		{
			return await _context.SaveChangesAsync(cancellationToken);
		}
		//public  async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		//{
		//	var entitiesWithEvents = ChangeTracker
		//		.Entries<BaseEntity<Guid>>()
		//		.Where(e => e.Entity.DomainEvents.Any())
		//		.ToList();

		//	var domainEvents = entitiesWithEvents
		//		.SelectMany(e => e.Entity.DomainEvents)
		//		.ToList();

		//	var result = await _context.SaveChangesAsync(cancellationToken);

		//	await _dispatcher.DispatchAsync(domainEvents);

		//	foreach (var entity in entitiesWithEvents)
		//	{
		//		entity.Entity.ClearDomainEvents();
		//	}

		//	return result;
		//}
	}
}