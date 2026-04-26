using Application.Common.Interfaces;
using Domain;
using Domain.Orders.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Features.Orders.Events
{
	public class OrderCompletedEventHandler : INotificationHandler<OrderCompletedEvent>
	{
		private readonly IAppDbContext _context;

		public OrderCompletedEventHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
		{
			// Get Orders
			var order = await _context.Orders
				.Where(o => o.Id == notification.OrderId)
				.Select(o => new
				{
					o.Id,
					Total = o.Items.Sum(i => i.Price * i.Quantity)
				})
				.FirstOrDefaultAsync(cancellationToken);

			if (order is null)
				return;

			// 🔥 Create Invoice
			var invoice = new Invoice(order.Id, order.Total);

			await _context.Invoices.AddAsync(invoice, cancellationToken);
			

			await _context.SaveChangesAsync(cancellationToken);
		}
	}
}
