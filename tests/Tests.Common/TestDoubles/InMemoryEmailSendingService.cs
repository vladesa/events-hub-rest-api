using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

public record SentNotification(string Subject, string Body);

public class InMemoryEmailSendingService : IEmailSendingService
{
    public List<SentNotification> SentNotifications { get; } = [];

    public Task SendNotificationAsync(string subject, string body, CancellationToken cancellationToken)
    {
        SentNotifications.Add(new SentNotification(subject, body));
        return Task.CompletedTask;
    }
}