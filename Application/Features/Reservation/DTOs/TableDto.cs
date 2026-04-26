using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Reservation.DTOs
{
	public class TableDto
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public int Capacity { get; set; }
	}
}
