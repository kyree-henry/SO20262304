using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;

namespace SO20262304.Application.Mapping;

public static class ProductMappingExtensions
{
  public static ProductModel ToModel(this Product entity)
    => new(
      entity.Id,
      entity.Sku,
      entity.Name,
      entity.StockQuantity,
      entity.ReorderLevel,
      entity.Price,
      entity.CreatedAt,
      entity.UpdatedAt);

  public static Product ToEntity(this CreateProductModel model)
    => new()
    {
      Sku = model.Sku,
      Name = model.Name,
      StockQuantity = model.StockQuantity,
      ReorderLevel = model.ReorderLevel,
      Price = model.Price
    };

  public static void ApplyUpdate(this Product entity, UpdateProductModel model)
  {
    if (model.Name is not null) entity.Name = model.Name;
    if (model.ReorderLevel.HasValue) entity.ReorderLevel = model.ReorderLevel.Value;
  }
}
