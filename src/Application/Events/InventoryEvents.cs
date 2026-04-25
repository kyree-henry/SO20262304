namespace SO20262304.Application.Events;

public record InventoryUpdateConfirmedEvent(Guid OrderId, DateTime ConfirmedAt);
