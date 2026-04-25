using Microsoft.Extensions.Logging;
using SO20262304.Application.Events;

namespace SO20262304.Infrastructure.EventHandlers;

public class InventoryAdjustedHandler
{
  private readonly ILogger<InventoryAdjustedHandler> _logger;

  public InventoryAdjustedHandler(ILogger<InventoryAdjustedHandler> logger)
  {
    _logger = logger;
  }

  public void Handle(InventoryAdjustedEvent @event)
  {
    _logger.LogInformation("Inventory adjusted for product {ProductId} ({Sku}). Old: {Old}. New: {New}. Reason: {Reason}",
      @event.ProductId, @event.Sku, @event.OldQuantity, @event.NewQuantity, @event.Reason);
  }
}