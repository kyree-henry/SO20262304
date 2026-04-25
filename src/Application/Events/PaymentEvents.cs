namespace SO20262304.Application.Events;

public record PaymentProcessedEvent(Guid OrderId, bool Success, string TransactionId, DateTime ProcessedAt);
public record OrderPaidEvent(Guid OrderId, decimal Amount, DateTime PaidAt);
public record PaymentFailedEvent(Guid OrderId, string Reason, DateTime FailedAt);
