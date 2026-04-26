using Application.Common.Results;
using Domain.Enums;
using MediatR;
namespace Application.Features.Orders { 
public record CreateOrderCommand(Guid? CustomerId,Guid? GuestUserId,DeliveryType DeliveryType) : IRequest<Result<Guid>>;
}
