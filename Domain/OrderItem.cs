
using Domain.Common;
namespace Domain
{
	public class OrderItem : BaseEntity<Guid>
	{
		public Guid OrderId { get; private set; }
		public Guid ProductId { get; private set; }

		public int Quantity { get; private set; }
		public decimal Price { get; private set; }
		public Order Order { get; private set; }
		private OrderItem() { }

		internal OrderItem(Guid productId, decimal price, int quantity) //Aggregate Root
		{
			if (quantity <= 0)
				throw new Exception("Invalid quantity");

			if (price <= 0)
				throw new Exception("Invalid price");

			ProductId = productId;
			Price = price;
			Quantity = quantity;
		}
		//  (Navigation for EF only)

		public void IncreaseQuantity(int quantity)
		{
			if (quantity <= 0)
				throw new Exception("Invalid quantity");

			Quantity += quantity;
		}
		public decimal GetTotal() => Price * Quantity;
	}
}