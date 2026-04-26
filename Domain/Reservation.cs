using Domain.Common;


namespace Domain
{
	public class Reservation : AuditableEntity<Guid>
	{
		public Guid TableId { get; private set; }
		public Guid? CustomerId { get; private set; }
		public Guid? GuestUserId { get; private set; }
		public DateTime ReservationTime { get; private set; }
		//public string CustomerName { get; private set; }
	
		public int NumberOfPeople { get; private set; }
		private Reservation() { }

		public Reservation(Guid tableId,Guid? customerId,Guid? guestUserId,DateTime reservationTime,int numberOfPeople)
		{
			if (customerId == null && guestUserId == null)
				throw new Exception("Reservation must have customer or guest");

			if (customerId != null && guestUserId != null)
				throw new Exception("Cannot have both");

			if (reservationTime < DateTime.UtcNow)
				throw new Exception("Invalid reservation time");

			if (numberOfPeople <= 0)
				throw new Exception("Invalid number of people");

			TableId = tableId;
			CustomerId = customerId;
			GuestUserId = guestUserId;
			ReservationTime = reservationTime;
			NumberOfPeople = numberOfPeople;
		}
	}
}
