namespace NotificationWebhookSystem.Models;

public class NotificationRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WebhookEventId { get; set; }
    public WebhookEvent? WebhookEvent { get; set; }
    public NotificationChannel Channel { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public string? Error { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? SentAt { get; set; }
}
