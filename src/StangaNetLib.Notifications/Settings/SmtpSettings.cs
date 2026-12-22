namespace StangaNetLib.Notifications.Settings;

/// <summary>Options for the SMTP e-mail channel registered by <c>AddStangaNetLibNotificationsSmtp</c>.</summary>
public sealed class SmtpSettings
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Notifications:Smtp";

    /// <summary>SMTP server host name. Required.</summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>SMTP server port. Default 587 (submission with STARTTLS); use 465 with <see cref="SmtpSecurity.SslOnConnect"/>.</summary>
    public int Port { get; set; } = 587;

    /// <summary>Transport security. Default <see cref="SmtpSecurity.StartTls"/>: never falls back to plain text.</summary>
    public SmtpSecurity Security { get; set; } = SmtpSecurity.StartTls;

    /// <summary>User name for SMTP authentication. Leave empty to send without authentication.</summary>
    public string? User { get; set; }

    /// <summary>Password for SMTP authentication.</summary>
    public string? Password { get; set; }

    /// <summary>Sender address (<c>From</c>). Required.</summary>
    public string From { get; set; } = string.Empty;

    /// <summary>Optional sender display name.</summary>
    public string? FromName { get; set; }

    /// <summary>Timeout for each SMTP operation, in seconds. Default 30.</summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Sends the notification body as HTML instead of plain text. Default <see langword="false"/>.
    /// Encode any user-supplied values in the template yourself when this is enabled.
    /// </summary>
    public bool HtmlBody { get; set; }
}
