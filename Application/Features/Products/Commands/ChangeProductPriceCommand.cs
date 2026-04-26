using Application.Common.Results;
using MediatR;

namespace Application.Features.Products.Commands
{
	public record ChangeProductPriceCommand(Guid ProductId,decimal NewPrice) : IRequest<Result>;
}
