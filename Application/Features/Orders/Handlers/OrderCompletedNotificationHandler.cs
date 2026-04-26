using Domain.Orders.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Orders.Handlers
{
	public class OrderCompletedNotificationHandler : INotificationHandler<OrderCompletedEvent>
	{
		public Task Handle(OrderCompletedEvent notification, CancellationToken cancellationToken)
		{
			Console.WriteLine($"Order {notification.OrderId} completed!");

			return Task.CompletedTask;
		}
	}
}
