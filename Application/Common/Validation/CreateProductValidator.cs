using Application.Features.Products.Commands;
using FluentValidation;

namespace Application.Common.Validation
{
	public class CreateProductValidator : AbstractValidator<CreateProductCommand>
	{
		public CreateProductValidator()
		{
		
			RuleFor(x => x.Request.Name)
				.NotEmpty()
				.MaximumLength(128);

			RuleFor(x => x.Request.Description)
				.NotEmpty();

			RuleFor(x => x.Request.Price)
				.GreaterThan(0);

			RuleFor(x => x.Request.CategoryId)
				.NotEmpty();
		}
	}
}
