using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
	public class TableConfiguration : IEntityTypeConfiguration<Table>
	{
		public void Configure(EntityTypeBuilder<Table> builder)
		{
			builder.HasKey(t => t.Id);

			builder.Property(t => t.Name)
				.HasMaxLength(64)
				.IsRequired();

			builder.Property(t => t.Capacity)
				.IsRequired();

			builder.Property(t => t.Status)
				.IsRequired();
		}
	}
}