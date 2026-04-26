using Application.Common.Results;
using Application.Features.Orders.DTOs;
using MediatR;

namespace Application.Features.Orders
{
	public record PlaceOrderCommand(PlaceOrderRequest Request): IRequest<Result<Guid>>;
}
