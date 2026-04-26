using Application.Features.Orders;
using FluentValidation;


namespace Application.Common.Validation
{
	public class AddItemToOrderValidator : AbstractValidator<AddItemToOrderCommand>
	{
		public AddItemToOrderValidator()
		{
			RuleFor(x => x.OrderId)
				.NotEmpty();

			RuleFor(x => x.ProductId)
				.NotEmpty();

			RuleFor(x => x.Quantity)
				.GreaterThan(0);
		}
	}
}
