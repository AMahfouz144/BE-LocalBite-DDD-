using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
	{
		public InvoiceRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<Invoice?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
		{
			return await _context.Invoices
				.FirstOrDefaultAsync(i => i.OrderId == orderId, cancellationToken);
		}
	}
}