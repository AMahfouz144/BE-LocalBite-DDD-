using Application.Common.Results;
using MediatR;
namespace Application.Features.Orders
{
	public record SetOrderAddressCommand(Guid OrderId,string Address): IRequest<Result>;
}
