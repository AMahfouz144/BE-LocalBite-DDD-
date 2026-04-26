using Application.Abstractions.Infrastructure;
using Application.Common;
using Application.Common.Behaviors;
using Application.Common.Interfaces;
using Infrastructre.Services.Image;
using MediatR;
using Persistence.ApplicationImplementations;
using Persistence.Core;
namespace BE_LocalBite.Core
{

	public static class DI
	{
		public static WebApplicationBuilder ConfigureAPI(this WebApplicationBuilder builder)
		{
			builder.Services.AddCors(options =>
			{
				options.AddPolicy("AllowAngular", policy =>
				{
					policy.SetIsOriginAllowed(origin =>
					{
						var uri = new Uri(origin);
						return uri.Host == "localhost" || uri.Host != null;
					})
					.AllowAnyHeader()
					.AllowAnyMethod();
				});
			});
			builder.Services.AddMediatR(typeof(ApplicationAssembly).Assembly);
			// marker class to get the assembly reference for MediatR registration
			//.Validation
			//.Exception Handling
			//.Handler
			builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));     
			builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));
			//builder.Services.RegisterApplication(builder.Configuration);
			builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
			builder.Services.AddScoped<IImageService, LocalImageService>();
			builder.Services.RegisterPersistence(builder.Configuration);
			return builder;
		}
	}
}

#region
//builder.Services.AddMediatR(cfg =>
//{
//	cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
//});

//var jwtSection = builder.Configuration.GetSection("Jwt");
//builder.Services.Configure<JwtConfiguration>(jwtSection);

//var secretKey = jwtSection["Secret"];
//builder.Services.AddAuthentication(options =>
//{
//	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//	options.RequireHttpsMetadata = false; // اجعلها true في بيئة الإنتاج
//	options.SaveToken = true;
//	options.TokenValidationParameters = new TokenValidationParameters
//	{
//		ValidateIssuerSigningKey = true,
//		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
//		ValidateIssuer = true,
//		ValidIssuer = jwtSection["Issuer"],
//		ValidateAudience = true,
//		ValidAudience = jwtSection["Audience"],
//		ValidateLifetime = true,
//		ClockSkew = TimeSpan.Zero
//	};
//});
// ==========================================

//builder.Services.AddScoped<ITokenService, TokenService>();
//builder.Services.RegisterInfrastructure(builder.Configuration);
//builder.Services.AddHttpContextAccessor();
//builder.Services.RegisterPersistence(builder.Configuration);
#endregion
