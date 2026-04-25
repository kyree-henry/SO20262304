namespace SO20262304.Application.Services;

public interface IPaymentService
{
  Task<bool> ProcessPayment(Guid orderId, decimal amount, CancellationToken ct = default);
}