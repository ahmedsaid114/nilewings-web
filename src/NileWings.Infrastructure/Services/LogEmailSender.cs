using Microsoft.Extensions.Logging;
using NileWings.Application.Abstractions;

namespace NileWings.Infrastructure.Services;

/// <summary>
/// Development mail sink. Swap for SMTP/SendGrid by registering another IEmailSender;
/// the application only ever calls this interface.
/// </summary>
public sealed class LogEmailSender(ILogger<LogEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        logger.LogInformation("EMAIL to {To} | {Subject}", to, subject);
        return Task.CompletedTask;
    }
}
