using Domain;

namespace Application.Abstractions
{
	public interface IReservationRepository : IGenericRepository<Reservation>
	{
		Task<List<Reservation>> GetByDateAsync(DateTime date, CancellationToken cancellationToken);
	}

}
