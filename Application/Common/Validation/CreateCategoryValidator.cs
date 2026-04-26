using Application.Features.Categories;
using FluentValidation;

namespace Application.Common.Validation
{
	public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
	{
		public CreateCategoryValidator()
		{
			RuleFor(x => x.Name)
				.NotEmpty()
				.MaximumLength(128);
		}
	}
}
