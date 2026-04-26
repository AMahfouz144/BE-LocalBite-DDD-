using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
	{
		public ReservationRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<List<Reservation>> GetByDateAsync(DateTime date, CancellationToken cancellationToken)
		{
			return await _context.Reservations
				.Where(r => r.ReservationTime.Date == date.Date)
				.ToListAsync(cancellationToken);
		}
	}
}