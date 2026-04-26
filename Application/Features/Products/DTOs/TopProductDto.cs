namespace Application.Features.Products.DTOs
{
	public class TopProductDto
	{
		public Guid ProductId { get; set; }
		public string Name { get; set; }
		public int TotalQuantity { get; set; }
		public decimal TotalRevenue { get; set; }
	}
}
