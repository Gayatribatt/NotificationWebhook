using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class InAppNotificationSender(ILogger<InAppNotificationSender> logger)
{
    public Task SendAsync(NotificationRecord notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("In-app notification stored for {Recipient}: {Subject}", notification.Recipient, notification.Subject);
        return Task.CompletedTask;
    }
}
