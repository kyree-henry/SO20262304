namespace SO20262304.Application.Events;

public record NotificationSentEvent(Guid OrderId, string Type, DateTime SentAt);
