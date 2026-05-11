using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Dto;

public class WebhookEventQuery
{
    public string? Source { get; set; }
    public string? EventType { get; set; }
    public WebhookEventStatus? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
