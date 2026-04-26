using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
	public interface IUserRepository : IGenericRepository<User>
	{
		Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
	}
}
