# StangaNetLib.Notifications

[![.NET CI](https://github.com/StangaNet/StangaNetLib.Notifications/actions/workflows/main.yml/badge.svg)](https://github.com/StangaNet/StangaNetLib.Notifications/actions/workflows/main.yml)
![NuGet](https://img.shields.io/badge/nuget-2.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)

Multi-channel notification dispatch (email, in-app, push) with template rendering, retry, and delivery tracking. Uses `Result` / `Guard` from [`StangaNetLib.Core`](https://github.com/StangaNet/StangaNetLib.Core); optional send resilience via [`StangaNetLib.Resilience`](https://github.com/StangaNet/StangaNetLib.Resilience).

## Installation

The package is hosted on **GitHub Packages** (pulls Core/Resilience from the same feed).

```xml
<!-- NuGet.config — source key must match your packageSourceCredentials -->
<configuration>
  <packageSources>
    <add key="StangaNet" value="https://nuget.pkg.github.com/StangaNet/index.json" />
  </packageSources>
</configuration>
```

```xml
<!-- .csproj -->
<PackageReference Include="StangaNetLib.Notifications" Version="2.0.0" />
```

## Supported frameworks

| Package version | Target frameworks | Status |
|---|---|---|
| 2.x | `net10.0`, `net11.0` | Active |
| 1.x (last: 1.1.1) | `net8.0`, `net9.0`, `net10.0` | Deprecated — no further updates, including security fixes |

.NET 8 and .NET 9 reached end of support on November 10, 2026. Projects that still target them can keep using `StangaNetLib.Notifications` 1.1.1; every new release targets .NET 10 and .NET 11 only.

Requires `StangaNetLib.Resilience` **1.0.0** (not 1.0.1). See [CHANGELOG.md](./CHANGELOG.md).

## How it's built

The 1.x line of this library was written by hand. From 2.0.0, it is developed together with several AI models (cloud-hosted and locally-run), and every change is reviewed by the maintainer before a release.

The 2.x line is an experimental environment: Semantic Versioning is respected, but the library is not guaranteed for critical production use. See [AI in StangaNet development](https://github.com/StangaNet/.github/blob/main/AI.md).

## Core Components

| Namespace | Components | Purpose |
|---|---|---|
| `StangaNetLib.Notifications.Abstractions` | `INotificationSender`, `INotificationChannelProvider`, `INotificationTemplateEngine`, `INotificationRepository` | Contracts |
| `StangaNetLib.Notifications.Models` | `NotificationRequest`, `NotificationRecord`, `NotificationTemplate`, … | Domain models |
| `StangaNetLib.Notifications.Settings` | `NotificationsSettings`, `SmtpSettings`, `SmtpSecurity` | Options |
| `StangaNetLib.Notifications.Extensions` | `AddStangaNetLibNotifications`, `AddStangaNetLibNotificationsSmtp` | DI |

## Quick Start

```csharp
builder.Services.AddStangaNetLibNotifications(builder.Configuration);
builder.Services.AddStangaNetLibNotificationsSmtp(builder.Configuration); // built-in e-mail channel
// Or your own channel: builder.Services.AddTransient<INotificationChannelProvider, MyPushProvider>();
// Optional: builder.Services.AddStangaNetLibResilience(...) for pipeline "Notifications"
```

## SMTP e-mail channel

`AddStangaNetLibNotificationsSmtp` registers an `INotificationChannelProvider` for `NotificationChannel.Email` that sends through SMTP with [MailKit](https://github.com/jstedfast/MailKit) (MIT). Settings are validated at startup.

```json
{
  "Notifications": {
    "Smtp": {
      "Host": "smtp.example.org",
      "Port": 587,
      "Security": "StartTls",
      "User": "mailer@example.org",
      "Password": "<from a secret store>",
      "From": "noreply@example.org",
      "FromName": "Example",
      "TimeoutSeconds": 30,
      "HtmlBody": false
    }
  }
}
```

| `Security` | Behavior |
|---|---|
| `StartTls` (default) | Upgrades the connection with STARTTLS and **fails** if the server does not offer it; never falls back to plain text |
| `SslOnConnect` | Implicit TLS from the first byte (port 465) |
| `None` | No encryption; only for local test servers such as Mailpit or smtp4dev |

- One SMTP connection per notification; retries and backoff come from `NotificationsSettings` and the optional resilience pipeline.
- Failures return `Notifications.Smtp.SendFailed` (or `Notifications.Smtp.InvalidRecipient` for a malformed address) and log only the recipient's domain.
- Each message carries an `X-Notification-Id` header with the notification id.
- Register only one `Email` provider: the dispatcher maps one provider per channel.

## License

Apache-2.0 — see [LICENSE](./LICENSE) and [NOTICE](./NOTICE).
