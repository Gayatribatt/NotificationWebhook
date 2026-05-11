namespace NotificationWebhookSystem.Models;

public enum WebhookEventStatus
{
    Queued = 0,
    Processing = 1,
    Processed = 2,
    Failed = 3,
    DeadLetter = 4
}
