using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
	public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
	{
		public void Configure(EntityTypeBuilder<OrderItem> builder)
		{
			builder.HasKey(oi => oi.Id);

			builder.Property(oi => oi.Price)
				.HasColumnType("decimal(18,2)")
				.IsRequired();

			builder.Property(oi => oi.Quantity)
				.IsRequired();
		
		}
	}
}