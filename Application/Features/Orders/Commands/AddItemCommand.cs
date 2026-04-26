using Application.Common.Results;
using MediatR;
namespace Application.Features.Orders
{
	public record AddItemToOrderCommand(Guid OrderId,Guid ProductId,int Quantity) : IRequest<Result>;
}
