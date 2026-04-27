using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Enums;
using SO20262304.Infrastructure.Persistence;
using Wolverine;

namespace SO20262304.Infrastructure.EventHandlers;

public class PaymentProcessedEventHandler
{
  public static async Task Handle(
    PaymentProcessedEvent @event,
    ApplicationDbContext db,
    IMessageBus bus,
    ILogger<PaymentProcessedEventHandler> logger,
    CancellationToken ct)
  {
    logger.LogInformation("Handling PaymentProcessedEvent for Order {OrderId}. Success: {Success}", @event.OrderId, @event.Success);
    
    Order order = await db.Orders.FirstOrDefaultAsync(x => x.Id == @event.OrderId, ct)
      ?? throw new InvalidOperationException($"Order {@event.OrderId} not found in background payment handler.");
    
    if (@event.Success)
    {
      logger.LogInformation("Setting Order {OrderId} status to Paid.", order.Id);
      order.Status = OrderStatus.Paid;
      await db.SaveChangesAsync(ct);
      await bus.PublishAsync(new OrderPaidEvent(order.Id, order.TotalPrice, DateTime.UtcNow));
    }
    else
    {
      logger.LogInformation("Setting Order {OrderId} status to Cancelled.", order.Id);
      order.Status = OrderStatus.Cancelled;
      await db.SaveChangesAsync(ct);
      await bus.PublishAsync(new PaymentFailedEvent(order.Id, "Payment gateway rejected request", DateTime.UtcNow));
    }
  }
}
