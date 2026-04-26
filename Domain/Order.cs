using Domain.Common;
using Domain.Enums;
using Domain.Orders.Events;


namespace Domain
{
	public class Order : AuditableEntity<Guid>
	{
		private readonly List<OrderItem> _items = new();

		public IReadOnlyCollection<OrderItem> Items => _items;

		public OrderStatus OrderStatus { get; private set; }
		public DeliveryType DeliveryType { get; private set; }

		public string? Address { get; private set; }
		public string? Notes { get; private set; }

		public Guid? CustomerId { get; private set; }
		//public User? Customer { get; private set; }  // ربطت Aggregate بـ Aggregate تاني     
		//كسرت DDD rule

		public Guid? GuestUserId { get; private set; }
		//public UserGuest? GuestUser { get; private set; } // ربطت Aggregate بـ Aggregate تاني 

		//Invariant Protection 
		private Order() { }
		
		public Order(Guid? customerId, Guid? guestUserId, DeliveryType deliveryType)
		{
			if (customerId == null && guestUserId == null)
				throw new Exception("Order must have customer or guest");

			if (customerId != null && guestUserId != null)
				throw new Exception("Order cannot have both");


			CustomerId = customerId;
			GuestUserId = guestUserId;
			DeliveryType = deliveryType;
			OrderStatus = OrderStatus.Pending;
		}
		public void SetAddress(string address)
		{
			if (DeliveryType != DeliveryType.Delivery)
				throw new Exception("Address only allowed for delivery");

			if (string.IsNullOrWhiteSpace(address))
				throw new Exception("Address is required");

			Address = address;
		}

		public void AddItem(Guid productId, decimal price, int quantity)
		{
			if (OrderStatus != OrderStatus.Pending)
				throw new Exception("Cannot modify closed order");

			var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);

			if (existingItem != null)
			{
				existingItem.IncreaseQuantity(quantity);
			}
			else
			{
				_items.Add(new OrderItem(productId, price, quantity));
			}
		}
		public void AddNote(string note)
		{
			if (string.IsNullOrWhiteSpace(note))
				throw new Exception("Note cannot be empty");
			Notes = note;
		}
		public decimal GetTotalPrice()
		{
			return _items.Sum(x => x.GetTotal());
			//return _items.Sum(x => x.Price * x.Quantity);
		}

		public void Complete()
		{
			if (!_items.Any())
				throw new Exception("Order is empty");

			if (DeliveryType == DeliveryType.Delivery && string.IsNullOrWhiteSpace(Address))
				throw new Exception("Address required before completing order");

			OrderStatus = OrderStatus.Completed;
			// 🔥 Raise Event
			AddDomainEvent(new OrderCompletedEvent(Id));
		}
	}
}
