using Application.Common.Results;
using Application.Features.Reservation.DTOs;
using MediatR;

namespace Application.Features.Reservation.Commands
{
	public record CreateReservationAdvancedCommand(CreateReservationRequest Request): IRequest<Result<Guid>>;
}
