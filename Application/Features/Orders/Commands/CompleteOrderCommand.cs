using Application.Common.Results;
using MediatR;


namespace Application.Features.Orders
{
	public record CompleteOrderCommand(Guid OrderId) : IRequest<Result>;
}
