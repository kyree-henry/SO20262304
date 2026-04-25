namespace SO20262304.Application.Events;

public record InventoryAdjustedEvent(
  Guid ProductId,
  string Sku,
  int OldQuantity,
  int NewQuantity,
  string Reason,
  DateTime OccurredAt);
