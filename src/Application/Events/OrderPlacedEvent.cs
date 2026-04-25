namespace SO20262304.Application.Events;

public record OrderPlacedEvent(
  Guid OrderId,
  string OrderNumber,
  int TotalItems,
  DateTime OccurredAt);
