using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class EmailNotificationSender(ILogger<EmailNotificationSender> logger)
{
    public Task SendAsync(NotificationRecord notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Email sent to {Recipient}: {Subject}", notification.Recipient, notification.Subject);
        return Task.CompletedTask;
    }
}
