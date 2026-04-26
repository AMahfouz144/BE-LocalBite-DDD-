using Application.Common.Results;
using MediatR;

namespace Application.Features.Categories
{
	public record CreateCategoryCommand(string Name) : IRequest<Result<Guid>>;
}
