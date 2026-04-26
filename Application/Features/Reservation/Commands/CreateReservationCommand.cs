using Application.Common.Results;
using MediatR;


namespace Application.Features.Reservations
{
	public record CreateReservationCommand(Guid TableId,DateTime ReservationTime,Guid? CustomerId,Guid? GuestUserId,int NumberOfPeople) :IRequest<Result<Guid>>;
}
