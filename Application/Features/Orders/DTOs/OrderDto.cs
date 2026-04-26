using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Orders
{
	public class OrderDetailsDto
	{
		public Guid Id { get; set; }
		public decimal TotalPrice { get; set; }
		public string Status { get; set; }
		public string DeliveryType { get; set; }

		public List<OrderItemDto> Items { get; set; }
	}

	public class OrderItemDto
	{
		public Guid ProductId { get; set; }
		public int Quantity { get; set; }
		public decimal Price { get; set; }
	}
}
