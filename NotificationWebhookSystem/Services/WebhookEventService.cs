using Microsoft.EntityFrameworkCore;
using NotificationWebhookSystem.Data;
using NotificationWebhookSystem.Dto;
using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class WebhookEventService(WebhookDbContext dbContext) : IWebhookEventService
{
    public async Task<WebhookEvent> EnqueueAsync(ReceiveWebhookRequest request, CancellationToken cancellationToken)
    {
        var webhookEvent = new WebhookEvent
        {
            Source = request.Source.Trim(),
            EventType = request.EventType.Trim(),
            Payload = request.Payload.GetRawText(),
            Status = WebhookEventStatus.Queued
        };

        dbContext.WebhookEvents.Add(webhookEvent);
        await dbContext.SaveChangesAsync(cancellationToken);
        return webhookEvent;
    }

    public async Task<PagedResponse<WebhookEventResponse>> GetEventsAsync(WebhookEventQuery query, CancellationToken cancellationToken)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var events = dbContext.WebhookEvents
            .Include(e => e.Notifications)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Source))
        {
            events = events.Where(e => e.Source == query.Source);
        }

        if (!string.IsNullOrWhiteSpace(query.EventType))
        {
            events = events.Where(e => e.EventType == query.EventType);
        }

        if (query.Status is not null)
        {
            events = events.Where(e => e.Status == query.Status.Value);
        }

        var total = await events.CountAsync(cancellationToken);
        var items = await events
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => ToResponse(e))
            .ToListAsync(cancellationToken);

        return new PagedResponse<WebhookEventResponse>(items, page, pageSize, total);
    }

    public async Task<WebhookEventResponse?> GetEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var webhookEvent = await dbContext.WebhookEvents
            .Include(e => e.Notifications)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EventId == eventId, cancellationToken);

        return webhookEvent is null ? null : ToResponse(webhookEvent);
    }

    public async Task<WebhookEventResponse?> RetryAsync(Guid eventId, CancellationToken cancellationToken)
    {
        var webhookEvent = await dbContext.WebhookEvents
            .Include(e => e.Notifications)
            .FirstOrDefaultAsync(e => e.EventId == eventId, cancellationToken);

        if (webhookEvent is null)
        {
            return null;
        }

        webhookEvent.Status = WebhookEventStatus.Queued;
        webhookEvent.LastError = null;
        webhookEvent.ProcessedAt = null;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(webhookEvent);
    }

    private static WebhookEventResponse ToResponse(WebhookEvent webhookEvent)
    {
        return new WebhookEventResponse(
            webhookEvent.EventId,
            webhookEvent.Source,
            webhookEvent.EventType,
            webhookEvent.Payload,
            webhookEvent.Status,
            webhookEvent.RetryCount,
            webhookEvent.MaxRetries,
            webhookEvent.LastError,
            webhookEvent.LastAttemptAt,
            webhookEvent.ProcessedAt,
            webhookEvent.CreatedAt,
            webhookEvent.Notifications
                .OrderBy(n => n.CreatedAt)
                .Select(n => new NotificationResponse(n.Id, n.Channel, n.Recipient, n.Subject, n.Message, n.Status, n.Error, n.CreatedAt, n.SentAt))
                .ToList());
    }
}
