using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
	public class Invoice : AuditableEntity<Guid>
	{
		public Guid OrderId { get; private set; }
		public decimal TotalAmount { get; private set; }

		private Invoice() { }

		public Invoice(Guid orderId, decimal totalAmount)
		{
			if (totalAmount <= 0)
				throw new Exception("Invalid total amount");

			OrderId = orderId;
			TotalAmount = totalAmount;
		}
	}
}
