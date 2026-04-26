using Application.Features.Orders;
using FluentValidation;

public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
	public CreateOrderValidator()
	{
		RuleFor(x => x)
			.Must(x => x.CustomerId != null || x.GuestUserId != null)
			.WithMessage("Order must have customer or guest");

		RuleFor(x => x)
			.Must(x => !(x.CustomerId != null && x.GuestUserId != null))
			.WithMessage("Order cannot have both customer and guest");
	}
}