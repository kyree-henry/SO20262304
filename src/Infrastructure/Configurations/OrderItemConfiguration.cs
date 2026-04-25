using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO20262304.Domain.Entities;

namespace SO20262304.Infrastructure.Configurations;

public class OrderItemConfiguration : EntityMapBase<OrderItem>
{
  protected override void MapMembers(EntityTypeBuilder<OrderItem> builder)
  {
    builder.Property(x => x.ProductSku)
      .IsRequired()
      .HasMaxLength(50);

    builder.Property(x => x.ProductName)
      .IsRequired()
      .HasMaxLength(200);

    builder.Property(x => x.UnitPrice)
      .HasPrecision(18, 2);

    builder.HasOne(x => x.Product)
      .WithMany()
      .HasForeignKey(x => x.ProductId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasIndex(x => new { x.OrderId, x.ProductId });
  }
}