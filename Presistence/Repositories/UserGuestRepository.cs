using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class UserGuestRepository : GenericRepository<UserGuest>, IUserGuestRepository
	{
		public UserGuestRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<UserGuest?> GetByPhoneAsync(string phone, CancellationToken cancellationToken)
		{
			return await _context.UserGuests
				.FirstOrDefaultAsync(g => g.Phone == phone, cancellationToken);
		}
	}
}