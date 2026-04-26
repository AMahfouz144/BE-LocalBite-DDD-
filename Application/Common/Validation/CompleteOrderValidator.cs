using Application.Features.Orders;
using FluentValidation;

namespace Application.Common.Validation
{
	public class CompleteOrderValidator : AbstractValidator<CompleteOrderCommand>
	{
		public CompleteOrderValidator()
		{
			RuleFor(x => x.OrderId)
				.NotEmpty();
		}
	}
}
