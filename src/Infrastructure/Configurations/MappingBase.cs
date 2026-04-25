using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using SO20262304.Domain.Entities;

namespace SO20262304.Infrastructure.Configurations;

public interface IEntityFrameWorkMapping
{
  void Map(ModelBuilder builder);
}

public abstract class EntityMapBase<T> : IEntityFrameWorkMapping where T : EntityBase<T>, new()
{
  public void Map(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<T>(entity =>
    {
      entity.ToTable(typeof(T).Name, "dbo");
      entity.UsePropertyAccessMode(PropertyAccessMode.Field);
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Id).IsRequired()
        .HasValueGenerator<SequentialGuidValueGenerator>()
        .ValueGeneratedOnAdd();

      MapMembers(entity);
    });
  }

  protected abstract void MapMembers(EntityTypeBuilder<T> modelBuilder);
}