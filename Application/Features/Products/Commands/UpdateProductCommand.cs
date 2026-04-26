using Application.Common.Results;
using MediatR;

namespace Application.Features.Products.Commands
{
	public record UpdateProductCommand(
		Guid Id,
		string Name,
		string Description
	) : IRequest<Result>;
}
