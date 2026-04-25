using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Domain.Enums;
using SO20262304.Infrastructure.Persistence;
using Wolverine;
using Wolverine.Attributes;

namespace SO20262304.Infrastructure.EventHandlers;

public class PaymentEventHandlers
{
  [Transactional]
  public static async Task Handle(
    PaymentProcessedEvent @event,
    ApplicationDbContext db,
    IMessageBus bus,
    CancellationToken ct)
  {
    Order order = await db.Orders.FirstAsync(x => x.Id == @event.OrderId, ct);
    
    if (@event.Success)
    {
      order.Status = OrderStatus.Paid;
      await db.SaveChangesAsync(ct);
      await bus.PublishAsync(new OrderPaidEvent(order.Id, order.TotalPrice, DateTime.UtcNow));
    }
    else
    {
      order.Status = OrderStatus.Cancelled;
      await db.SaveChangesAsync(ct);
      await bus.PublishAsync(new PaymentFailedEvent(order.Id, "Payment gateway rejected request", DateTime.UtcNow));
    }
  }
}
