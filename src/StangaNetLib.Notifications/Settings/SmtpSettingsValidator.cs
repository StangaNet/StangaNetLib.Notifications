using MimeKit;
using StangaNetLib.Core.Validators;

namespace StangaNetLib.Notifications.Settings;

internal sealed class SmtpSettingsValidator : SettingsValidatorBase<SmtpSettings>
{
    protected override void ValidateCore(SmtpSettings options, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(options.Host))
            errors.Add($"{nameof(options.Host)} is required.");

        if (options.Port is < 1 or > 65535)
            errors.Add($"{nameof(options.Port)} must be between 1 and 65535.");

        if (!Enum.IsDefined(options.Security))
            errors.Add($"{nameof(options.Security)} must be StartTls, SslOnConnect, or None.");

        if (string.IsNullOrWhiteSpace(options.From) || !MailboxAddress.TryParse(options.From, out _))
            errors.Add($"{nameof(options.From)} must be a valid e-mail address.");

        if (options.TimeoutSeconds is < 1 or > 600)
            errors.Add($"{nameof(options.TimeoutSeconds)} must be between 1 and 600.");

        if (!string.IsNullOrEmpty(options.Password) && string.IsNullOrWhiteSpace(options.User))
            errors.Add($"{nameof(options.User)} is required when {nameof(options.Password)} is set.");
    }
}
