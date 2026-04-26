

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistence.Configurations
{
	public class CategoryConfiguration : IEntityTypeConfiguration<Category>
	{
		public void Configure(EntityTypeBuilder<Category> builder)
		{
			builder.HasKey(c => c.Id);

			builder.Property(c => c.Name)
				.HasMaxLength(128)
				.IsRequired();

			builder.Property(c => c.IsActive);
		}
	}
}
