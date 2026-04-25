namespace SO20262304.Application.Events;

public record LowStockDetectedEvent(
  Guid ProductId,
  string Sku,
  int CurrentStock,
  int ReorderLevel,
  DateTime OccurredAt);
