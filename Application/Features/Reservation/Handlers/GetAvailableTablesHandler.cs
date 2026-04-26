using Application.Common.Interfaces;
using Application.Common.Results;
using Application.Features.Reservation.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.Features.Reservations
{
	public class GetAvailableTablesHandler: IRequestHandler<GetAvailableTablesQuery, Result<List<TableDto>>>
	{
		private readonly IAppDbContext _context;

		public GetAvailableTablesHandler(IAppDbContext context)
		{
			_context = context;
		}

		public async Task<Result<List<TableDto>>> Handle(
			GetAvailableTablesQuery request,
			CancellationToken cancellationToken)
		{
			// Get all tables that not reserve (Avaliable Tables)
			var tables = await _context.Tables
				.Where(t => !_context.Reservations
					.Any(r =>
						r.TableId == t.Id &&
						r.ReservationTime == request.ReservationTime))
				.Select(t => new TableDto
				{
					Id = t.Id,
					Name = t.Name,
					Capacity = t.Capacity
				})
				.ToListAsync(cancellationToken);

			return Result<List<TableDto>>.Success(tables);
		}
	}
}
