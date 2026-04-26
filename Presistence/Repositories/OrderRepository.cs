using Application.Abstractions;
using Domain;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class OrderRepository : GenericRepository<Order>, IOrderRepository
	{
		public OrderRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<Order?> GetWithItemsAsync(Guid id, CancellationToken cancellationToken)
		{
			return await _context.Orders
				.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

			//return await _context.Orders
			//				.Include("_items") // private field
			//				.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);


		}

		public async Task<List<Order>> GetPendingOrdersAsync(CancellationToken cancellationToken)
		{
			return await _context.Orders
				.Where(o => o.OrderStatus == OrderStatus.Pending)
				.ToListAsync(cancellationToken);
		}

		public async Task<List<Order>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken cancellationToken)
		{
			return await _context.Orders
				.Where(o => o.CustomerId == customerId)
				.ToListAsync(cancellationToken);
		}
	}
}