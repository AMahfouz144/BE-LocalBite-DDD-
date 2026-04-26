using Domain.Enums;

namespace Application.Features.Orders.DTOs
{
	public class PlaceOrderRequest
	{
		public Guid? CustomerId { get; set; }
		public Guid? GuestUserId { get; set; }

		public DeliveryType DeliveryType { get; set; }
		public string? Address { get; set; }
		public string? Notes { get; set; }

		public List<PlaceOrderItemDto> Items { get; set; } = new();
	}

	public class PlaceOrderItemDto
	{
		public Guid ProductId { get; set; }
		public int Quantity { get; set; }
	}
}
