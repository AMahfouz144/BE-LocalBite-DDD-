namespace Application.Features.Reservation.DTOs
{
	public class CreateReservationRequest
	{
		public Guid? CustomerId { get; set; }
		public Guid? GuestUserId { get; set; }

		public DateTime DateTime { get; set; }
		public int NumberOfPeople { get; set; }
	}
}
