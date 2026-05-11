using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public interface INotificationDispatcher
{
    Task DispatchAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken);
}
