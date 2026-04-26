using Application.Common.Interfaces;
using Application.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace Application.Features.Reservations
{
	public class CreateReservationHandler: IRequestHandler<CreateReservationCommand, Result<Guid>>
	{
		private readonly IAppDbContext _context;

		public CreateReservationHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<Guid>> Handle(CreateReservationCommand request,CancellationToken cancellationToken)
		{
			//  check if Table is exsit
			var tableExists =
			 await _context.Tables
			.AnyAsync(t => t.Id == request.TableId, cancellationToken);

			if (!tableExists)
				return Result<Guid>.Failure("Table not found");

			// check if there is reserviation 
			var isReserved = await _context.Reservations
				.AnyAsync(r =>
					r.TableId == request.TableId &&
					r.ReservationTime == request.ReservationTime,
					cancellationToken);

			if (isReserved)
				return Result<Guid>.Failure("Table already reserved at this time");

			// create reservation
			var reservation = new Domain.Reservation(request.TableId,request.CustomerId,request.GuestUserId,request.ReservationTime,request.NumberOfPeople);

			await _context.Reservations.AddAsync(reservation, cancellationToken);

			await _context.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(reservation.Id);
		}
	}
}
