namespace SO20262304.Application.Events;

public record InventoryReplenishedEvent(
  Guid ProductId,
  string Sku,
  int QuantityAdded,
  int NewStock,
  DateTime OccurredAt);
