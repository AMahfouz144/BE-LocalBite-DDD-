using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
	public void Configure(EntityTypeBuilder<Order> builder)
	{
		builder.HasKey(o => o.Id);

		builder.Property(o => o.OrderStatus).IsRequired();
		builder.Property(o => o.DeliveryType).IsRequired();

		builder.Property(o => o.Address)
			.HasMaxLength(256);

		builder.Property(o => o.Notes)
			.HasMaxLength(512);

		builder.HasMany(o => o.Items)
		.WithOne(i => i.Order)
		.HasForeignKey(i => i.OrderId)
		.OnDelete(DeleteBehavior.Cascade);

		builder.Metadata.FindNavigation(nameof(Order.Items))!
			.SetPropertyAccessMode(PropertyAccessMode.Field);
	}
}