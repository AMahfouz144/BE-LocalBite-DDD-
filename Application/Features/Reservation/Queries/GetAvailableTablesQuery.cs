using Application.Common.Results;
using Application.Features.Reservation.DTOs;
using MediatR;


namespace Application.Features.Reservations
{
	public record GetAvailableTablesQuery(
	DateTime ReservationTime
) : IRequest<Result<List<TableDto>>>;
}
