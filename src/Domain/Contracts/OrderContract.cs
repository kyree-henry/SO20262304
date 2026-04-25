namespace SO20262304.Domain.Contracts;

public record OrderItemModel(Guid ProductId, int Quantity);

public record OrderModel(
  Guid Id,
  string OrderNumber,
  string Status,
  decimal TotalPrice,
  List<OrderItemDetailModel> Items,
  DateTime CreatedAt,
  DateTime? UpdatedAt);

public record OrderItemDetailModel(
  Guid ProductId,
  string ProductSku,
  string ProductName,
  int Quantity,
  decimal UnitPrice);
