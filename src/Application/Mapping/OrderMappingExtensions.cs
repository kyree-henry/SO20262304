using SO20262304.Domain.Contracts;
using SO20262304.Domain.Entities;

namespace SO20262304.Application.Mapping;

public static class OrderMappingExtensions
{
  public static OrderModel ToModel(this Order entity)
    => new(
      entity.Id,
      entity.OrderNumber,
      entity.Status.ToString(),
      entity.TotalPrice,
      entity.Items.Select(i => i.ToModel()).ToList(),
      entity.CreatedAt,
      entity.UpdatedAt);

  public static OrderItemDetailModel ToModel(this OrderItem entity)
    => new(
      entity.ProductId,
      entity.ProductSku,
      entity.ProductName,
      entity.Quantity,
      entity.UnitPrice);
}
