using Application.Abstractions;
using Application.Common.Results;
using Application.Features.Reservation.Commands;
using Domain;
using Domain.Enums;
using MediatR;

namespace Application.Features.Reservation
{
	public class CreateAdvancedReservationHandler
		: IRequestHandler<CreateReservationAdvancedCommand, Result<Guid>>
	{
		private readonly IGenericRepository<Table> _tableRepo;
		private readonly IGenericRepository<Domain.Reservation> _reservationRepo;
		private readonly IUnitOfWork _unitOfWork;

		public CreateAdvancedReservationHandler(
			IGenericRepository<Table> tableRepo,
			IGenericRepository<Domain.Reservation> reservationRepo,
			IUnitOfWork unitOfWork)
		{
			_tableRepo = tableRepo;
			_reservationRepo = reservationRepo;
			_unitOfWork = unitOfWork;
		}

		public async Task<Result<Guid>> Handle(CreateReservationAdvancedCommand request,CancellationToken cancellationToken)
		{
			var req = request.Request;

			//  1. Validate
			if (req.NumberOfPeople <= 0)
				return Result<Guid>.Failure("Invalid number of people");

			//  2. Get available tables
			var tables = await _tableRepo.FindAsync(
				t => t.Capacity >= req.NumberOfPeople && t.Status == TableStatus.Available);

			var table = tables
				.OrderBy(t => t.Capacity) // smallest fit
				.FirstOrDefault();

			if (table is null)
				return Result<Guid>.Failure("No available table");

			//  3. Check conflicts 
			var exists = await _reservationRepo.AnyAsync(r =>r.TableId == table.Id &&r.ReservationTime == req.DateTime);

			if (exists)
				return Result<Guid>.Failure("Table already reserved at this time");

			//  4. Create Reservation
			var reservation = new Domain.Reservation(
				table.Id,
				req.CustomerId,
				req.GuestUserId,
				req.DateTime,
				req.NumberOfPeople);

			await _reservationRepo.AddAsync(reservation, cancellationToken);
			await _unitOfWork.SaveChangesAsync(cancellationToken);

			return Result<Guid>.Success(reservation.Id);
		}
	}
}
