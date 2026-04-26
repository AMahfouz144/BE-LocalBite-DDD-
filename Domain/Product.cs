using Domain.Common;
namespace Domain
{

	//[Table(nameof(Product))]
	public class Product : AuditableEntity<Guid>
	{
		public string Name { get; private set; }
		public string Description { get; private set; }
		public decimal Price { get; private set; }

		public string? ImageUrl { get; private set; }
		public bool IsActive { get; private set; }

		public Guid CategoryId { get; private set; }

		private Product() { }

		public Product(string name, string description, decimal price, Guid categoryId)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new Exception("Name is required");

			if (price <= 0)
				throw new Exception("Invalid price");

			Name = name;
			Description = description;
			Price = price;
			CategoryId = categoryId;
			IsActive = true;
		}

		public void UpdatePrice(decimal newPrice)
		{
			if (newPrice <= 0)
				throw new Exception("Invalid price");

			Price = newPrice;
		}
		public void UpdateDetails(string name, string description)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new Exception("Name is required");

			Name = name;
			Description = description;
		}
		public void SetImage(string imageUrl)
		{
			ImageUrl = imageUrl;
		}
		public void Deactivate()
		{
			IsActive = false;
		}
	}
}