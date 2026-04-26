
using Application.Common.Results;
using MediatR;

namespace Application.Features.Orders.Queries
{
	public record GetOrderDetailsQuery(Guid OrderId): IRequest<Result<OrderDetailsDto>>;
}
