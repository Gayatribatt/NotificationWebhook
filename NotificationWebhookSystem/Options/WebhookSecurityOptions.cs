namespace NotificationWebhookSystem.Options;

public class WebhookSecurityOptions
{
    public const string SectionName = "WebhookSecurity";
    public string ApiKeyHeaderName { get; set; } = "X-Webhook-Api-Key";
    public string ApiKey { get; set; } = "dev-webhook-key";
    public bool RequireSignature { get; set; }
    public string SignatureHeaderName { get; set; } = "X-Webhook-Signature";
    public string SignatureSecret { get; set; } = "dev-signature-secret";
}
