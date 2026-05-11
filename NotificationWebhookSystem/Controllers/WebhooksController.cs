using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NotificationWebhookSystem.Dto;
using NotificationWebhookSystem.Services;

namespace NotificationWebhookSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WebhooksController(IWebhookEventService webhookEventService) : ControllerBase
{
    [HttpPost("receive")]
    [EnableRateLimiting("webhooks")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Receive([FromBody] ReceiveWebhookRequest request, CancellationToken cancellationToken)
    {
        var webhookEvent = await webhookEventService.EnqueueAsync(request, cancellationToken);

        return AcceptedAtAction(
            nameof(AdminWebhookEventsController.GetById),
            "AdminWebhookEvents",
            new { eventId = webhookEvent.EventId },
            new
            {
                webhookEvent.EventId,
                webhookEvent.Status,
                message = "Webhook accepted and queued for processing."
            });
    }
}
