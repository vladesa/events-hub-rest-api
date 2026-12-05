namespace Application.Common.Interfaces.Services;

public interface IEmailSendingService
{
    Task SendNotificationAsync(string subject, string body, CancellationToken cancellationToken);
}