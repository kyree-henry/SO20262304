namespace SO20262304.Application.Events;

public record InventoryReservedEvent(
  Guid ProductId,
  string Sku,
  int QuantityReserved,
  int RemainingStock,
  DateTime OccurredAt);
