using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO20262304.Domain.Entities;
using SO20262304.Infrastructure.Configurations;

namespace SO20262304.Infrastructure.Configurations;

public class ProductConfiguration : EntityMapBase<Product>
{
  protected override void MapMembers(EntityTypeBuilder<Product> builder)
  {
    builder.Property(x => x.Sku)
      .IsRequired()
      .HasMaxLength(50);

    builder.HasIndex(x => x.Sku)
      .IsUnique();

    builder.Property(x => x.Name)
      .IsRequired()
      .HasMaxLength(200);

    builder.Property(x => x.StockQuantity)
      .IsRequired();

    builder.Property(x => x.ReorderLevel)
      .IsRequired();

    builder.Property(x => x.Price)
      .HasPrecision(18, 2);
  }
}