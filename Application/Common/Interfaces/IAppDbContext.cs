using Domain;
using Microsoft.EntityFrameworkCore;


namespace Application.Common.Interfaces
{
	public interface IAppDbContext
	{
		DbSet<Order> Orders { get; }
		DbSet<OrderItem> OrderItems { get; }
		DbSet <Invoice> Invoices { get; }
		DbSet<Product> Products { get; }
		DbSet<Reservation> Reservations { get; }
		DbSet<Table> Tables { get; }
		DbSet<Category> Categories { get; }


		Task<int> SaveChangesAsync(CancellationToken cancellationToken);
	}
}
