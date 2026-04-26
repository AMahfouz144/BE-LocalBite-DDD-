using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistence.Configurations
{
	public class UserConfiguration : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> builder)
		{
			builder.HasKey(u => u.Id);

			builder.Property(u => u.FullName)
				.HasMaxLength(128)
				.IsRequired();

			builder.Property(u => u.Email)
				.HasMaxLength(128)
				.IsRequired();

			builder.Property(u => u.Phone)
				.HasMaxLength(64);

			builder.Property(u => u.HashPassword)
				.IsRequired();
		}
	}
}
