# Notification Webhook System

ASP.NET Core Web API for receiving external webhook events, storing them in SQL Server, processing them in the background, and dispatching notifications.

## Features

- `POST /api/webhooks/receive` webhook receiver
- JSON payload support for GitHub, Stripe, and custom systems
- API key validation with optional HMAC SHA-256 signature verification
- Entity Framework Core with SQL Server storage
- Background processing with `BackgroundService`
- Email, SMS, and in-app notification sender abstractions
- Retry handling and dead-letter status for exhausted retries
- Admin APIs for logs, event history, and manual retry
- Rate limiting, Swagger, request logging, global exception handling
- Simple admin dashboard at `/admin.html`

## Run

```powershell
dotnet restore
dotnet run
```

The default database uses SQL Server LocalDB:

```json
"Server=(localdb)\\MSSQLLocalDB;Database=NotificationWebhookSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Update `appsettings.json` if you want to use a full SQL Server instance.

## Sample Webhook

```powershell
curl -X POST https://localhost:7001/api/webhooks/receive `
  -H "Content-Type: application/json" `
  -H "X-Webhook-Api-Key: dev-webhook-key" `
  -d "{\"source\":\"GitHub\",\"eventType\":\"issue.opened\",\"payload\":{\"repository\":\"demo/repo\",\"issueNumber\":42}}"
```

## Admin APIs

Use `X-Admin-Api-Key: dev-admin-key`.

- `GET /api/admin/webhook-events`
- `GET /api/admin/webhook-events/{eventId}`
- `POST /api/admin/webhook-events/{eventId}/retry`

## Optional Signature Verification

Set `WebhookSecurity:RequireSignature` to `true`. The receiver expects `X-Webhook-Signature` to contain either the raw HMAC SHA-256 hex digest or `sha256=<digest>` computed over the raw request body using `WebhookSecurity:SignatureSecret`.

## Simulate Retry Failure

Include `"forceFailure": true` inside the payload. The background worker will retry until `MaxRetries` is reached, then move the event to `DeadLetter`.
