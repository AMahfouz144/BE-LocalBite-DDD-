using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
	public class UserGuestConfiguration : IEntityTypeConfiguration<UserGuest>
	{
		public void Configure(EntityTypeBuilder<UserGuest> builder)
		{
			builder.HasKey(ug => ug.Id);

			builder.Property(ug => ug.Name)
				.HasMaxLength(128);

			builder.Property(ug => ug.Phone)
				.HasMaxLength(64);

			builder.Property(ug => ug.Email)
				.HasMaxLength(128);
		}
	}
}