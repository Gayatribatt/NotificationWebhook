using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Dto;

public record WebhookEventResponse(
    Guid EventId,
    string Source,
    string EventType,
    string Payload,
    WebhookEventStatus Status,
    int RetryCount,
    int MaxRetries,
    string? LastError,
    DateTimeOffset? LastAttemptAt,
    DateTimeOffset? ProcessedAt,
    DateTimeOffset CreatedAt,
    IReadOnlyCollection<NotificationResponse> Notifications);

public record NotificationResponse(
    Guid Id,
    NotificationChannel Channel,
    string Recipient,
    string Subject,
    string Message,
    NotificationStatus Status,
    string? Error,
    DateTimeOffset CreatedAt,
    DateTimeOffset? SentAt);
