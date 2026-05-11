using Microsoft.EntityFrameworkCore;
using NotificationWebhookSystem.Data;
using NotificationWebhookSystem.Models;

namespace NotificationWebhookSystem.Services;

public class WebhookProcessingService(IServiceScopeFactory scopeFactory, ILogger<WebhookProcessingService> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Webhook background processor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNextBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Webhook processor loop failed.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task ProcessNextBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WebhookDbContext>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<INotificationDispatcher>();

        var events = await dbContext.WebhookEvents
            .Where(e => e.Status == WebhookEventStatus.Queued ||
                        (e.Status == WebhookEventStatus.Failed && e.RetryCount < e.MaxRetries))
            .OrderBy(e => e.CreatedAt)
            .Take(10)
            .ToListAsync(cancellationToken);

        foreach (var webhookEvent in events)
        {
            await ProcessEventAsync(dbContext, dispatcher, webhookEvent, cancellationToken);
        }
    }

    private static async Task ProcessEventAsync(
        WebhookDbContext dbContext,
        INotificationDispatcher dispatcher,
        WebhookEvent webhookEvent,
        CancellationToken cancellationToken)
    {
        webhookEvent.Status = WebhookEventStatus.Processing;
        webhookEvent.LastAttemptAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        try
        {
            await dispatcher.DispatchAsync(webhookEvent, cancellationToken);
            webhookEvent.Status = WebhookEventStatus.Processed;
            webhookEvent.ProcessedAt = DateTimeOffset.UtcNow;
            webhookEvent.LastError = null;
        }
        catch (Exception ex)
        {
            webhookEvent.RetryCount++;
            webhookEvent.LastError = ex.Message;
            webhookEvent.Status = webhookEvent.RetryCount >= webhookEvent.MaxRetries
                ? WebhookEventStatus.DeadLetter
                : WebhookEventStatus.Failed;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
