using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class EmailSendingService(ILogger<EmailSendingService> logger) : IEmailSendingService
{
    public Task SendNotificationAsync(string subject, string body, CancellationToken cancellationToken)
    {
        logger.LogInformation("Sending email notification. Subject: {Subject}. Body: {Body}", subject, body);
        return Task.CompletedTask;
    }
}