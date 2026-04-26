using Domain.Common;

namespace Domain
{
	public class Category : BaseEntity<Guid>
	{
		private readonly List<Product> _products = new();

		public string Name { get; private set; }
		public bool IsActive { get; private set; }

		public IReadOnlyCollection<Product> Products => _products;

		private Category() { }

		public Category(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
				throw new Exception("Category name is required");

			Name = name;
			IsActive = true;
		}
		internal void AddProduct(Product product)
		{
			_products.Add(product);
		}
		public void Deactivate()
		{
			IsActive = false;
		}
	}
}
