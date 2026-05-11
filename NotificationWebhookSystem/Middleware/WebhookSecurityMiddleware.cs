using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using NotificationWebhookSystem.Options;

namespace NotificationWebhookSystem.Middleware;

public class WebhookSecurityMiddleware(RequestDelegate next, IOptions<WebhookSecurityOptions> options)
{
    private readonly WebhookSecurityOptions _options = options.Value;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.Equals("/api/webhooks/receive", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(_options.ApiKeyHeaderName, out var apiKey) ||
            !FixedTimeEquals(apiKey.ToString(), _options.ApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid webhook API key." });
            return;
        }

        if (_options.RequireSignature)
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            var expected = ComputeSignature(body, _options.SignatureSecret);
            if (!context.Request.Headers.TryGetValue(_options.SignatureHeaderName, out var supplied) ||
                !FixedTimeEquals(NormalizeSignature(supplied.ToString()), expected))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Invalid webhook signature." });
                return;
            }
        }

        await next(context);
    }

    private static string ComputeSignature(string body, string secret)
    {
        var key = Encoding.UTF8.GetBytes(secret);
        var payload = Encoding.UTF8.GetBytes(body);
        using var hmac = new HMACSHA256(key);
        return Convert.ToHexString(hmac.ComputeHash(payload)).ToLowerInvariant();
    }

    private static string NormalizeSignature(string signature)
    {
        const string sha256Prefix = "sha256=";
        return signature.StartsWith(sha256Prefix, StringComparison.OrdinalIgnoreCase)
            ? signature[sha256Prefix.Length..].ToLowerInvariant()
            : signature.ToLowerInvariant();
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        return leftBytes.Length == rightBytes.Length &&
               CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
