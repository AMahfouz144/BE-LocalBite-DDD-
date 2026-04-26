using Application.Features.Orders;
using FluentValidation;

namespace Application.Common.Validation
{
	public class SetOrderAddressValidator : AbstractValidator<SetOrderAddressCommand>
	{
		public SetOrderAddressValidator()
		{
			RuleFor(x => x.OrderId)
				.NotEmpty();

			RuleFor(x => x.Address)
				.NotEmpty()
				.MaximumLength(256);
		}
	}
}
