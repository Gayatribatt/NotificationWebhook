# Notification Webhook System

An ASP.NET Core Web API project that receives webhook events from external systems, stores them in SQL Server, processes them in the background, and sends notifications.

## Features

- Webhook receiver: `POST /api/webhooks/receive`
- Supports JSON payloads from GitHub, Stripe, and custom applications
- API key validation with optional HMAC SHA-256 signature verification
- SQL Server storage using Entity Framework Core
- Background event processing using `BackgroundService`
- Email, SMS, and in-app notification sender examples
- Retry handling for failed webhook events
- Admin APIs for webhook logs, event history, and manual retry
- Swagger documentation
- Rate limiting
- Request logging and global exception handling
- Simple admin dashboard at `/admin.html`

## Project Structure

```text
NotificationWebhookSystem.sln
NotificationWebhookSystem/
  Controllers/
  Data/
  Dto/
  Middleware/
  Models/
  Options/
  Services/
  wwwroot/admin.html
```

## Requirements

- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or later

## Run the Project

```powershell
dotnet restore
dotnet build
dotnet run --project NotificationWebhookSystem/NotificationWebhookSystem.csproj
```

Default database connection in `appsettings.json`:

```json
"Server=(localdb)\\MSSQLLocalDB;Database=NotificationWebhookSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

## Webhook Request Example

```powershell
curl -X POST https://localhost:7001/api/webhooks/receive `
  -H "Content-Type: application/json" `
  -H "X-Webhook-Api-Key: dev-webhook-key" `
  -d "{\"source\":\"GitHub\",\"eventType\":\"issue.opened\",\"payload\":{\"repository\":\"demo/repo\",\"issueNumber\":42}}"
```

## Admin APIs

Use this header:

```text
X-Admin-Api-Key: dev-admin-key
```

Endpoints:

- `GET /api/admin/webhook-events`
- `GET /api/admin/webhook-events/{eventId}`
- `POST /api/admin/webhook-events/{eventId}/retry`

## Dashboard

After running the application, open:

```text
/admin.html
```

The dashboard lets you view events and retry failed events.
