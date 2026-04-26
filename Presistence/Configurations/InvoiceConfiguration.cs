using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
	public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
	{
		public void Configure(EntityTypeBuilder<Invoice> builder)
		{
			builder.HasKey(i => i.Id);

			builder.Property(i => i.TotalAmount)
				.HasColumnType("decimal(18,2)")
				.IsRequired();

			builder.Property(i => i.OrderId)
				.IsRequired();

			// Relationship
			builder.HasOne<Order>()
				.WithMany()
				.HasForeignKey(i => i.OrderId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}