using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
	public interface IInvoiceRepository : IGenericRepository<Invoice>
	{
		Task<Invoice?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken);
	}
}
