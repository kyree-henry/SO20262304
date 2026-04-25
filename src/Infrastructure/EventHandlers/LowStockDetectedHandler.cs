using Microsoft.Extensions.Logging;
using SO20262304.Application.Events;

namespace SO20262304.Infrastructure.EventHandlers;

public class LowStockDetectedHandler
{
  private readonly ILogger<LowStockDetectedHandler> _logger;

  public LowStockDetectedHandler(ILogger<LowStockDetectedHandler> logger)
  {
    _logger = logger;
  }

  public void Handle(LowStockDetectedEvent @event)
  {
    _logger.LogWarning("LOW STOCK DETECTED for product {ProductId} ({Sku}). Current Stock: {Stock}. Reorder Level: {Level}",
      @event.ProductId, @event.Sku, @event.CurrentStock, @event.ReorderLevel);
  }
}