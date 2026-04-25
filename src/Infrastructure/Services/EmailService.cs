using Microsoft.Extensions.Logging;
using SO20262304.Application.Services;

namespace SO20262304.Infrastructure.Services;

public class EmailService(ILogger<EmailService> logger) : IEmailService
{
  public async Task SendEmail(string to, string subject, string body, CancellationToken ct = default)
  {
    logger.LogInformation("Sending email to {To} with subject '{Subject}'...", to, subject);
    await Task.Delay(500, ct);
    logger.LogInformation("Email sent to {To}.", to);
  }
}