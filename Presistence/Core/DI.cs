using Application.Abstractions;
using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Context;
using Persistence.Repositories;

namespace Persistence.Core
{
	public static class DI
	{
		public static void RegisterPersistence(this IServiceCollection services, IConfiguration config)
		{
			var connection = config.GetConnectionString("DefaultConnection");
			services.AddDbContext<AppDbContext>(o => o.UseSqlServer(config.GetConnectionString("DefaultConnection")));
			services.AddScoped<IAppDbContext, AppDbContext>();
			services.AddScoped<IOrderRepository, OrderRepository>();
			services.AddScoped<IProductRepository, ProductRepository>();
			services.AddScoped<ICategoryRepository, CategoryRepository>();
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IUserGuestRepository, UserGuestRepository>();
			services.AddScoped<ITableRepository, TableRepository>();
			services.AddScoped<IReservationRepository, ReservationRepository>();
			services.AddScoped<IInvoiceRepository, InvoiceRepository>();
			services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
			services.AddScoped<IUnitOfWork, UnitOfWork>();

		}
	}
}
