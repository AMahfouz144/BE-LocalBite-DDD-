using Application.Features.Reservations;
using FluentValidation;


namespace Application.Common.Validation
{
	public class CreateReservationValidator : AbstractValidator<CreateReservationCommand>
	{
		public CreateReservationValidator()
		{
			RuleFor(x => x.TableId).NotEmpty();

			RuleFor(x => x.CustomerId)
				.NotEmpty()
				.When(x => x.GuestUserId == null);

			RuleFor(x => x.GuestUserId)
				.NotEmpty()
				.When(x => x.CustomerId == null);

			RuleFor(x => x.ReservationTime)
				.GreaterThan(DateTime.UtcNow);
		}
	}
}
