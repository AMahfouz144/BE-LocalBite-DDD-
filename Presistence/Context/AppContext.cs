using Application.Common.Interfaces;
using Domain;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context
{
	public class AppDbContext : DbContext, IAppDbContext
	{
		private readonly IDomainEventDispatcher _dispatcher;

		public AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventDispatcher dispatcher)
			: base(options)
		{
			_dispatcher = dispatcher;
		}

		public DbSet<User> Users => Set<User>();
		public DbSet<UserGuest> UserGuests => Set<UserGuest>();
		public DbSet<Product> Products => Set<Product>();
		public DbSet<Category> Categories => Set<Category>();
		public DbSet<Order> Orders => Set<Order>();
		public DbSet<OrderItem> OrderItems => Set<OrderItem>();
		public DbSet<Table> Tables => Set<Table>();
		public DbSet<Reservation> Reservations => Set<Reservation>();
		public DbSet<Invoice> Invoices => Set<Invoice>();

		protected override void OnModelCreating(ModelBuilder builder)
		{
			builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
		}
		public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			// 1.Collect Entities that have Domain Events
			var entitiesWithEvents = ChangeTracker
				.Entries<BaseEntity<Guid>>()
				.Where(e => e.Entity.DomainEvents.Any())
				.ToList();

			// 2.Collect all Domain Events
			var domainEvents = entitiesWithEvents
				.SelectMany(e => e.Entity.DomainEvents)
				.ToList();

			// 3.Save data first
			var result = await base.SaveChangesAsync(cancellationToken);

			// 4.Dispatch Domain Events
			await _dispatcher.DispatchAsync(domainEvents);

			// 5.Clear Domain Events
			foreach (var entity in entitiesWithEvents)
			{
				entity.Entity.ClearDomainEvents();
			}

			return result;
		}

	}
}