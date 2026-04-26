using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
	public interface IOrderRepository : IGenericRepository<Order>
	{
		Task<Order?> GetWithItemsAsync(Guid id, CancellationToken cancellationToken);

		Task<List<Order>> GetPendingOrdersAsync(CancellationToken cancellationToken);

		Task<List<Order>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken cancellationToken);
	}
}
