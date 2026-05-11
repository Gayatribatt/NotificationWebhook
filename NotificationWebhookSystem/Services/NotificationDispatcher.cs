using System.Text.Json;
using NotificationWebhookSystem.Data;
using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class NotificationDispatcher(
    WebhookDbContext dbContext,
    EmailNotificationSender emailSender,
    SmsNotificationSender smsSender,
    InAppNotificationSender inAppSender,
    ILogger<NotificationDispatcher> logger) : INotificationDispatcher
{
    public async Task DispatchAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        if (ShouldForceFailure(webhookEvent.Payload))
        {
            throw new InvalidOperationException("Payload requested a simulated processing failure.");
        }

        var notifications = BuildNotifications(webhookEvent);
        foreach (var notification in notifications)
        {
            try
            {
                await SendAsync(notification, cancellationToken);
                notification.Status = NotificationStatus.Sent;
                notification.SentAt = DateTimeOffset.UtcNow;
            }
            catch (Exception ex)
            {
                notification.Status = NotificationStatus.Failed;
                notification.Error = ex.Message;
                logger.LogError(ex, "Failed to send {Channel} notification for event {EventId}", notification.Channel, webhookEvent.EventId);
                throw;
            }

            webhookEvent.Notifications.Add(notification);
            dbContext.Notifications.Add(notification);
        }
    }

    private Task SendAsync(NotificationRecord notification, CancellationToken cancellationToken)
    {
        return notification.Channel switch
        {
            NotificationChannel.Email => emailSender.SendAsync(notification, cancellationToken),
            NotificationChannel.Sms => smsSender.SendAsync(notification, cancellationToken),
            NotificationChannel.InApp => inAppSender.SendAsync(notification, cancellationToken),
            _ => throw new NotSupportedException($"Unsupported notification channel {notification.Channel}.")
        };
    }

    private static List<NotificationRecord> BuildNotifications(WebhookEvent webhookEvent)
    {
        var subject = $"{webhookEvent.Source}: {webhookEvent.EventType}";
        var message = $"Webhook event {webhookEvent.EventId} from {webhookEvent.Source} was processed.";

        var channel = ResolveChannel(webhookEvent.EventType);
        return
        [
            new NotificationRecord
            {
                WebhookEventId = webhookEvent.EventId,
                Channel = channel,
                Recipient = ResolveRecipient(channel),
                Subject = subject,
                Message = message
            }
        ];
    }

    private static NotificationChannel ResolveChannel(string eventType)
    {
        if (eventType.Contains("sms", StringComparison.OrdinalIgnoreCase) ||
            eventType.Contains("payment.failed", StringComparison.OrdinalIgnoreCase))
        {
            return NotificationChannel.Sms;
        }

        if (eventType.Contains("inapp", StringComparison.OrdinalIgnoreCase) ||
            eventType.Contains("issue", StringComparison.OrdinalIgnoreCase))
        {
            return NotificationChannel.InApp;
        }

        return NotificationChannel.Email;
    }

    private static string ResolveRecipient(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Email => "admin@example.com",
            NotificationChannel.Sms => "+15551234567",
            NotificationChannel.InApp => "admin-user",
            _ => "admin"
        };
    }

    private static bool ShouldForceFailure(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        return document.RootElement.TryGetProperty("forceFailure", out var forceFailure) &&
               forceFailure.ValueKind == JsonValueKind.True;
    }
}
