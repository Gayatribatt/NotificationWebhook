using NotificationWebhookSystem.Dto;
using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public interface IWebhookEventService
{
    Task<WebhookEvent> EnqueueAsync(ReceiveWebhookRequest request, CancellationToken cancellationToken);
    Task<PagedResponse<WebhookEventResponse>> GetEventsAsync(WebhookEventQuery query, CancellationToken cancellationToken);
    Task<WebhookEventResponse?> GetEventAsync(Guid eventId, CancellationToken cancellationToken);
    Task<WebhookEventResponse?> RetryAsync(Guid eventId, CancellationToken cancellationToken);
}
