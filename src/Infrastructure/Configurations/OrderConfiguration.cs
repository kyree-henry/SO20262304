using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SO20262304.Domain.Entities;
using SO20262304.Infrastructure.Configurations;

namespace SO20262304.Infrastructure.Configurations;

public class OrderConfiguration : EntityMapBase<Order>
{
  protected override void MapMembers(EntityTypeBuilder<Order> builder)
  {
    builder.Property(x => x.OrderNumber)
      .IsRequired()
      .HasMaxLength(50);

    builder.HasIndex(x => x.OrderNumber)
      .IsUnique();

    builder.Property(x => x.Status)
      .HasConversion<string>()
      .HasMaxLength(20);

    builder.Property(x => x.TotalPrice)
      .HasPrecision(18, 2);

    builder.HasMany(x => x.Items)
      .WithOne(x => x.Order)
      .HasForeignKey(x => x.OrderId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
