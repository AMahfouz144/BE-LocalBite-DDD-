namespace Application.Features.Orders.DTOs
{
	public class OrderListDto
	{
		public Guid Id { get; set; }
		public decimal TotalPrice { get; set; }
		public string Status { get; set; }
	}
}
