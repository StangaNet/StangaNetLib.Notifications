namespace StangaNetLib.Notifications.Settings;

/// <summary>Transport security for <see cref="SmtpSettings"/>.</summary>
public enum SmtpSecurity
{
    /// <summary>Connect in plain text and upgrade with STARTTLS; fails if the server does not offer it. Default (port 587).</summary>
    StartTls,

    /// <summary>TLS from the first byte (implicit TLS, port 465).</summary>
    SslOnConnect,

    /// <summary>No encryption. Only for local test servers such as Mailpit or smtp4dev.</summary>
    None,
}
