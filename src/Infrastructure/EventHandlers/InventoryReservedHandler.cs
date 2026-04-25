using Microsoft.Extensions.Logging;
using SO20262304.Application.Events;

namespace SO20262304.Infrastructure.EventHandlers;

public class InventoryReservedHandler
{
  private readonly ILogger<InventoryReservedHandler> _logger;

  public InventoryReservedHandler(ILogger<InventoryReservedHandler> logger)
  {
    _logger = logger;
  }

  public void Handle(InventoryReservedEvent @event)
  {
    _logger.LogInformation("Inventory reserved for product {ProductId} ({Sku}). Quantity: {Quantity}. Remaining: {Remaining}",
      @event.ProductId, @event.Sku, @event.QuantityReserved, @event.RemainingStock);
  }
}