# Changelog

All notable changes to **StangaNetLib.Notifications** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]


## [2.1.0] - 2026-12-22

### Added
- SMTP e-mail channel: `AddStangaNetLibNotificationsSmtp()` / `AddStangaNetLibNotificationsSmtp(IConfiguration)` register an `INotificationChannelProvider` for `NotificationChannel.Email` built on MailKit. `SmtpSettings` (section `Notifications:Smtp`) is validated at startup.
- `SmtpSecurity`: `StartTls` (default, fails if the server does not offer STARTTLS), `SslOnConnect`, `None` (local test servers only).
- Errors `Notifications.Smtp.SendFailed` and `Notifications.Smtp.InvalidRecipient`; logs include only the recipient's domain. Messages carry an `X-Notification-Id` header.
- Dependencies: `MailKit` 5.2.0 (MIT) and `Microsoft.Extensions.Logging.Abstractions` 10.0.16.

## [2.0.0] - 2026-12-18

### Removed
- **Breaking:** drop the `net8.0` and `net9.0` target frameworks — .NET 8 and .NET 9 reached end of support on 2026-11-10. Projects on .NET 8/9 can keep using 1.1.1; the 1.x line is deprecated and receives no further updates.

### Changed
- Target `net10.0` and `net11.0`; build with .NET SDK 11. No public API changes.
- Update dependencies: `Microsoft.Extensions.Configuration.Abstractions` 8.0.0 → 10.0.16, `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.2 → 10.0.16, `Microsoft.Extensions.Options` 8.0.2 → 10.0.16, `Microsoft.Extensions.Options.ConfigurationExtensions` 8.0.0 → 10.0.16, `StangaNetLib.Core` 1.0.1 → 2.0.0, `StangaNetLib.Resilience` 1.0.2 → 2.0.0.
- Update test dependencies.

## [1.1.1] - 2026-12-18

### Changed
- Update dependencies: `StangaNetLib.Core` 1.0.0 → 1.0.1, `StangaNetLib.Resilience` 1.0.0 → 1.0.2.
- Update test dependencies and align repository tooling (EditorConfig, .gitattributes, .gitignore, Directory.Build.props).

## [1.1.0] - 2026-10-23

### Added
- In-app inbox: `IInboxService`, `IsRead`/`ReadAt` on `NotificationRecord`, repository inbox queries.
- Channel enable flags (`EnableEmail`, `EnableInApp`, `EnablePush`) — disabled channels skip without error.

## [1.0.1] - 2026-10-23

### Changed
- Add `net10.0` target framework alongside `net8.0` and `net9.0`.
- Require .NET SDK 10 (global.json) to multi-target `net8.0` / `net9.0` / `net10.0`; opt in Microsoft.Testing.Platform as the `dotnet test` runner.

## [1.0.0] - 2026-10-18

### Added
- Multi-channel dispatch via `INotificationSender` / `INotificationChannelProvider` (email, in-app, push).
- Template engine (`INotificationTemplateEngine` / `SimpleTemplateEngine`) with `{{token}}` substitution.
- In-memory repository and channel provider for tests/dev; delivery tracking and status.
- Built-in retry loop or optional `IResilientExecutor` pipeline `"Notifications"`.
- `NotificationsSettings` with options validation; DI via `AddStangaNetLibNotifications`.
- Dual targeting `net8.0` / `net9.0`, XML docs, symbols (`snupkg`), package icon, and MSBuild consumer metadata stamp.
- Depends on `StangaNetLib.Core` 1.0.0 and `StangaNetLib.Resilience` 1.0.0; Microsoft.Extensions.* pinned to 8.x.
- CI via shared StangaNet reusable workflow (push / PR / manual; publish outside PRs).

[Unreleased]: https://github.com/StangaNet/StangaNetLib.Notifications/compare/v2.1.0...HEAD
[2.1.0]: https://github.com/StangaNet/StangaNetLib.Notifications/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/StangaNet/StangaNetLib.Notifications/compare/v1.1.1...v2.0.0
[1.1.1]: https://github.com/StangaNet/StangaNetLib.Notifications/compare/v1.1.0...v1.1.1
[1.0.1]: https://github.com/StangaNet/StangaNetLib.Notifications/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/StangaNet/StangaNetLib.Notifications/releases/tag/v1.0.0
