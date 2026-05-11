using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class SmsNotificationSender(ILogger<SmsNotificationSender> logger)
{
    public Task SendAsync(NotificationRecord notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("SMS sent to {Recipient}: {Message}", notification.Recipient, notification.Message);
        return Task.CompletedTask;
    }
}
