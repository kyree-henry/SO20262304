namespace SO20262304.Application.Services;

public interface IEmailService
{
  Task SendEmail(string to, string subject, string body, CancellationToken ct = default);
}
