using Microsoft.Extensions.Logging;
using SO20262304.Application.Services;
using SO20262304.Application.Events;
using Wolverine;

namespace SO20262304.Infrastructure.EventHandlers;

public class FinalConfirmationHandlers
{
  public static async Task Handle(
    OrderPaidEvent @event,
    IEmailService emailService,
    IMessageBus bus,
    ILogger<FinalConfirmationHandlers> logger,
    CancellationToken ct)
  {
    logger.LogInformation("Order {OrderId} is paid. Sending confirmations...", @event.OrderId);
    
    await emailService.SendEmail("customer@example.com", "Order Paid", $"Your order {@event.OrderId} has been paid successfully.");
    
    await bus.PublishAsync(new NotificationSentEvent(@event.OrderId, "Email", DateTime.UtcNow));
    await bus.PublishAsync(new InventoryUpdateConfirmedEvent(@event.OrderId, DateTime.UtcNow));
  }
}