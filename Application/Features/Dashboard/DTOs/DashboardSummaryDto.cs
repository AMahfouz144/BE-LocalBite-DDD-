using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Dashboard.DTOs
{
	public class DashboardSummaryDto
	{
		public int TotalOrders { get; set; }
		public decimal TotalRevenue { get; set; }
		public int TotalProducts { get; set; }
		public int TotalCategories { get; set; }
	}
}
