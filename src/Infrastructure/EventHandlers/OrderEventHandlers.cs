using Microsoft.EntityFrameworkCore;
using SO20262304.Application.Services;
using SO20262304.Application.Events;
using SO20262304.Domain.Entities;
using SO20262304.Infrastructure.Persistence;
using Wolverine;

namespace SO20262304.Infrastructure.EventHandlers;

public class OrderEventHandlers
{
  public static async Task Handle(
    OrderPlacedEvent @event,
    ApplicationDbContext db,
    IPaymentService paymentService,
    IMessageBus bus,
    CancellationToken ct)
  {
    Order order = await db.Orders.FirstAsync(x => x.Id == @event.OrderId, ct);
    
    bool paymentSuccess = await paymentService.ProcessPayment(order.Id, order.TotalPrice, ct);
    
    if (paymentSuccess)
    {
      await bus.PublishAsync(new PaymentProcessedEvent(order.Id, true, $"TX-{Guid.NewGuid()}", DateTime.UtcNow));
    }
    else
    {
      await bus.PublishAsync(new PaymentProcessedEvent(order.Id, false, string.Empty, DateTime.UtcNow));
    }
  }
}