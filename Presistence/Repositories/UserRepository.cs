using Application.Abstractions;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Repositories
{
	public class UserRepository : GenericRepository<User>, IUserRepository
	{
		public UserRepository(AppDbContext context) : base(context)
		{
		}

		public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
		{
			return await _context.Users
				.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
		}
	}
}