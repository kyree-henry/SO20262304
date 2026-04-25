using Microsoft.Extensions.Logging;
using SO20262304.Application.Services;

namespace SO20262304.Infrastructure.Services;

public class PaymentService(ILogger<PaymentService> logger) : IPaymentService
{
  public async Task<bool> ProcessPayment(Guid orderId, decimal amount, CancellationToken ct = default)
  {
    logger.LogInformation("Processing payment for Order {OrderId} of amount {Amount}...", orderId, amount);
    await Task.Delay(1000, ct);
    bool success = amount > 200;
    
    if (success)
    {
      logger.LogInformation("Payment for Order {OrderId} processed successfully.", orderId);
    }
    else
    {
      logger.LogWarning("Payment for Order {OrderId} failed. Amount {Amount} is below the $200 threshold.", orderId, amount);
    }

    return success;
  }
}