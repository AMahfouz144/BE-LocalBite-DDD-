namespace Domain.Enums
{
	public enum DeliveryType
	{
		Delivery,
		Pickup
	}

	public enum OrderType
	{
		DineIn,
		Delivery,
		Takeaway
	}

	public enum OrderStatus
	{
		Pending,
		Preparing,
		Ready,
		Completed,
		Cancelled
	}

	public enum TableStatus
	{
		Available = 1,
		Reserved = 2,
		Occupied = 3,
		Disabled = 4
	}

	public enum SessionStatus
	{
		Open,
		Closed
	}

	public enum PaymentMethod
	{
		Cash,
		Card,
		Vodafone
	}

	public enum PaymentStatus
	{
		Pending,
		Paid,
		Failed
	}

	public enum UserRole
	{
		Admin,
		Cashier,
		Kitchen
	}
}