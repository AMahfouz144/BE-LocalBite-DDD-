using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistence.Configurations
{
	public class ProductConfiguration : IEntityTypeConfiguration<Product>
	{
		public void Configure(EntityTypeBuilder<Product> builder)
		{
			builder.HasKey(p => p.Id);

			builder.Property(p => p.Name)
				.HasMaxLength(128)
				.IsRequired();

			builder.Property(p => p.Description)
				.HasMaxLength(256);

			builder.Property(p => p.Price)
				.HasColumnType("decimal(18,2)");

			builder.Property(p => p.IsActive);

			builder.HasOne<Category>()
				.WithMany()
				.HasForeignKey(p => p.CategoryId);
		}
	}
}
