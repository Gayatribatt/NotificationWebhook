using Microsoft.AspNetCore.Mvc;
using NotificationWebhookSystem.Dto;
using NotificationWebhookSystem.Services;

namespace NotificationWebhookSystem.Controllers;

[ApiController]
[Route("api/admin/webhook-events")]
public class AdminWebhookEventsController(IWebhookEventService webhookEventService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResponse<WebhookEventResponse>>> GetAll(
        [FromQuery] WebhookEventQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await webhookEventService.GetEventsAsync(query, cancellationToken));
    }

    [HttpGet("{eventId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<WebhookEventResponse>> GetById(Guid eventId, CancellationToken cancellationToken)
    {
        var webhookEvent = await webhookEventService.GetEventAsync(eventId, cancellationToken);
        return webhookEvent is null ? NotFound() : Ok(webhookEvent);
    }

    [HttpPost("{eventId:guid}/retry")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<WebhookEventResponse>> Retry(Guid eventId, CancellationToken cancellationToken)
    {
        var webhookEvent = await webhookEventService.RetryAsync(eventId, cancellationToken);
        return webhookEvent is null ? NotFound() : Ok(webhookEvent);
    }
}
