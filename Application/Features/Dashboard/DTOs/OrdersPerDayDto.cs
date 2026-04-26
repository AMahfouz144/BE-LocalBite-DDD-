namespace Application.Features.Dashboard.DTOs
{
	public class OrdersPerDayDto
	{
		public DateTime Date { get; set; }
		public int TotalOrders { get; set; }
		public decimal TotalRevenue { get; set; }
	}
}
