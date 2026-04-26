using Application.Features.Tables;
using FluentValidation;

namespace Application.Common.Validation
{
	public class CreateTableValidator : AbstractValidator<CreateTableCommand>
	{
		public CreateTableValidator()
		{
			RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
			RuleFor(x => x.Capacity).GreaterThan(0);
		}
	}
}
