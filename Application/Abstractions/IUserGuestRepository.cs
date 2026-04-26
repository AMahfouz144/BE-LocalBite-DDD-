using Domain;


namespace Application.Abstractions
{
	public interface IUserGuestRepository : IGenericRepository<UserGuest>
	{
		Task<UserGuest?> GetByPhoneAsync(string phone, CancellationToken cancellationToken);
	}
}
