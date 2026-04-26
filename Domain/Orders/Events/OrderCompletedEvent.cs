using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Orders.Events
{
	public class OrderCompletedEvent : DomainEvent
	{
		public Guid OrderId { get; }

		public OrderCompletedEvent(Guid orderId)
		{
			OrderId = orderId;
		}
	}
}
