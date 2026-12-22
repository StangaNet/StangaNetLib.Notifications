using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MimeKit;
using StangaNetLib.Core.Common;
using StangaNetLib.Core.Guards;
using StangaNetLib.Notifications.Abstractions;
using StangaNetLib.Notifications.Models;
using StangaNetLib.Notifications.Settings;

namespace StangaNetLib.Notifications.Implementations;

/// <summary>
/// Delivers <see cref="NotificationChannel.Email"/> notifications over SMTP with MailKit. One connection per message;
/// retries are left to <see cref="INotificationSender"/>. Logs only the recipient's domain, never the full address.
/// </summary>
internal sealed class SmtpEmailChannelProvider(
    IOptions<SmtpSettings> options,
    ILogger<SmtpEmailChannelProvider>? logger = null) : INotificationChannelProvider
{
    internal const string InvalidRecipientCode = "Notifications.Smtp.InvalidRecipient";
    internal const string SendFailedCode = "Notifications.Smtp.SendFailed";

    private readonly SmtpSettings _settings = options.Value;
    private readonly ILogger _logger = logger ?? NullLogger<SmtpEmailChannelProvider>.Instance;

    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task<Result> SendAsync(NotificationRecord record, CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(record, nameof(record));

        if (!MailboxAddress.TryParse(record.RecipientAddress, out var recipient))
            return Result.Failure(new Error(
                InvalidRecipientCode, "The recipient address is not a valid e-mail address.", ErrorType.Validation));

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName ?? string.Empty, _settings.From));
        message.To.Add(recipient);
        message.Subject = record.Subject ?? string.Empty;
        message.Body = new TextPart(_settings.HtmlBody ? "html" : "plain") { Text = record.Body };
        if (!string.IsNullOrEmpty(record.Id))
            message.Headers.Add("X-Notification-Id", record.Id);

        try
        {
            using var client = new SmtpClient { Timeout = _settings.TimeoutSeconds * 1000 };
            await client.ConnectAsync(_settings.Host, _settings.Port, ToMailKit(_settings.Security), cancellationToken)
                .ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(_settings.User))
                await client.AuthenticateAsync(_settings.User, _settings.Password ?? string.Empty, cancellationToken)
                    .ConfigureAwait(false);
            await client.SendAsync(new SmtpSendRequest(message), cancellationToken).ConfigureAwait(false);
            await client.DisconnectAsync(quit: true, cancellationToken).ConfigureAwait(false);
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "E-mail notification {NotificationId} to *@{Domain} could not be sent.",
                record.Id, recipient.Domain);
            return Result.Failure(new Error(SendFailedCode, $"SMTP delivery failed: {ex.Message}", ErrorType.Internal));
        }
    }

    internal static SecureSocketOptions ToMailKit(SmtpSecurity security) => security switch
    {
        SmtpSecurity.SslOnConnect => SecureSocketOptions.SslOnConnect,
        SmtpSecurity.None => SecureSocketOptions.None,
        _ => SecureSocketOptions.StartTls,
    };
}
