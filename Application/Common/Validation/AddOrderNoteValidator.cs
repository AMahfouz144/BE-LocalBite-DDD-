using Application.Features.Orders;
using FluentValidation;

namespace Application.Common.Validation
{
	public class AddOrderNoteValidator : AbstractValidator<AddOrderNoteCommand>
	{
		public AddOrderNoteValidator()
		{
			RuleFor(x => x.OrderId)
				.NotEmpty();

			RuleFor(x => x.Note)
				.NotEmpty()
				.MaximumLength(500);
		}
	}
}
