using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
	public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
	{
		public void Configure(EntityTypeBuilder<Reservation> builder)
		{
			builder.HasKey(r => r.Id);

			builder.Property(r => r.CustomerId)
				.IsRequired(false);

			builder.Property(r => r.GuestUserId)
				.IsRequired(false);

			builder.Property(r => r.ReservationTime)
				.IsRequired();

			builder.Property(r => r.TableId)
				.IsRequired();

			// Relationship
			builder.HasOne<Table>()
				.WithMany()
				.HasForeignKey(r => r.TableId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}