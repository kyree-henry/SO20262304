using Microsoft.Extensions.Logging;
using SO20262304.Application.Events;

namespace SO20262304.Infrastructure.EventHandlers;

public class InventoryReplenishedHandler
{
  private readonly ILogger<InventoryReplenishedHandler> _logger;

  public InventoryReplenishedHandler(ILogger<InventoryReplenishedHandler> logger)
  {
    _logger = logger;
  }

  public void Handle(InventoryReplenishedEvent @event)
  {
    _logger.LogInformation("Inventory replenished for product {ProductId} ({Sku}). Added: {Added}. New Stock: {NewStock}",
      @event.ProductId, @event.Sku, @event.QuantityAdded, @event.NewStock);
  }
}