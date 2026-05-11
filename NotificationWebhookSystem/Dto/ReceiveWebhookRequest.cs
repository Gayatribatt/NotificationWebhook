using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace NotificationWebhookSystem.Dto;

public class ReceiveWebhookRequest
{
    [Required, MaxLength(100)]
    public string Source { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string EventType { get; set; } = string.Empty;

    [Required]
    public JsonElement Payload { get; set; }
}
