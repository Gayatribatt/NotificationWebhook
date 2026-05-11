namespace NotificationWebhookSystem.Options;

public class AdminAuthOptions
{
    public const string SectionName = "AdminAuth";
    public string ApiKeyHeaderName { get; set; } = "X-Admin-Api-Key";
    public string ApiKey { get; set; } = "dev-admin-key";
    public string? JwtSigningKey { get; set; }
}
