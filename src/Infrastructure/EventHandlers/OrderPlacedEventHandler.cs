using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SO20262304.Application.Services;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Infrastructure.Persistence;
using Wolverine;
using Wolverine.Attributes;

namespace SO20262304.Infrastructure.EventHandlers;

public class OrderPlacedEventHandler
{
  public static async Task Handle(
    OrderPlacedEvent @event,
    ApplicationDbContext db,
    IPaymentService paymentService,
    IMessageBus bus,
    ILogger<OrderPlacedEventHandler> logger,
    CancellationToken ct)
  {
    logger.LogInformation("Handling OrderPlacedEvent for Order {OrderId}...", @event.OrderId);
    
    Order order = await db.Orders.FirstOrDefaultAsync(x => x.Id == @event.OrderId, ct)
      ?? throw new InvalidOperationException($"Order {@event.OrderId} not found in background handler.");
    
    bool paymentSuccess = await paymentService.ProcessPayment(order.Id, order.TotalPrice, ct);
    
    if (paymentSuccess)
    {
      logger.LogInformation("Payment for Order {OrderId} succeeded. Publishing PaymentProcessedEvent.", order.Id);
      await bus.PublishAsync(new PaymentProcessedEvent(order.Id, true, $"TX-{Guid.NewGuid()}", DateTime.UtcNow));
    }
    else
    {
      logger.LogWarning("Payment for Order {OrderId} failed. Publishing PaymentProcessedEvent.", order.Id);
      await bus.PublishAsync(new PaymentProcessedEvent(order.Id, false, string.Empty, DateTime.UtcNow));
    }
  }
}