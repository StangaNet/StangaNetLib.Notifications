using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StangaNetLib.Notifications.Extensions;

namespace StangaNetLib.Notifications.Tests;

public sealed class SmtpEmailChannelProviderTests
{
    private static SmtpEmailChannelProvider Provider(int port, SmtpSecurity security = SmtpSecurity.None, Action<SmtpSettings>? configure = null)
    {
        var settings = new SmtpSettings
        {
            Host = "127.0.0.1",
            Port = port,
            Security = security,
            From = "noreply@school.example",
            FromName = "School",
            TimeoutSeconds = 5,
        };
        configure?.Invoke(settings);
        return new SmtpEmailChannelProvider(Options.Create(settings));
    }

    private static NotificationRecord Record(string address = "mario.rossi@example.org") => new()
    {
        Id = "n-1",
        RecipientId = "u-1",
        RecipientAddress = address,
        Channel = NotificationChannel.Email,
        Subject = "Nuovo documento",
        Body = "È stato pubblicato un documento.",
    };

    [Fact]
    public async Task Send_DeliversPlainTextMessage()
    {
        await using var server = new FakeSmtpServer();

        var result = await Provider(server.Port).SendAsync(Record());

        result.IsSuccess.Should().BeTrue();
        server.Recipients.Should().ContainSingle().Which.Should().Contain("mario.rossi@example.org");
        var message = server.Messages.Should().ContainSingle().Subject;
        message.Should().Contain("From: School <noreply@school.example>")
            .And.Contain("Subject: Nuovo documento")
            .And.Contain("X-Notification-Id: n-1")
            .And.Contain("Content-Type: text/plain");
    }

    [Fact]
    public async Task Send_WithHtmlBody_UsesTextHtml()
    {
        await using var server = new FakeSmtpServer();

        await Provider(server.Port, configure: s => s.HtmlBody = true).SendAsync(Record());

        server.Messages.Single().Should().Contain("Content-Type: text/html");
    }

    [Fact]
    public async Task Send_Authenticates_WhenUserIsSet()
    {
        await using var server = new FakeSmtpServer(offerAuth: true);

        var result = await Provider(server.Port, configure: s =>
        {
            s.User = "mailer";
            s.Password = "test-password";
        }).SendAsync(Record());

        result.IsSuccess.Should().BeTrue();
        server.AuthenticatedUser.Should().Be("mailer");
        server.AuthenticatedPassword.Should().Be("test-password");
    }

    [Fact]
    public async Task StartTls_ServerWithoutStartTls_FailsInsteadOfSendingInPlainText()
    {
        await using var server = new FakeSmtpServer();

        var result = await Provider(server.Port, SmtpSecurity.StartTls).SendAsync(Record());

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(SmtpEmailChannelProvider.SendFailedCode);
        server.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task InvalidRecipient_FailsWithoutConnecting()
    {
        await using var server = new FakeSmtpServer();

        var result = await Provider(server.Port).SendAsync(Record("not an address"));

        result.Error.Code.Should().Be(SmtpEmailChannelProvider.InvalidRecipientCode);
        server.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task UnreachableServer_Fails()
    {
        var result = await Provider(UnusedPort()).SendAsync(Record());

        result.Error.Code.Should().Be(SmtpEmailChannelProvider.SendFailedCode);
    }

    [Theory]
    [InlineData("", "a@b.it", null, null, "Host")]
    [InlineData("smtp", "not-an-address", null, null, "From")]
    [InlineData("smtp", "a@b.it", null, "secret", "User")]
    public void Validator_RejectsInvalidSettings(string host, string from, string? user, string? password, string field)
    {
        var result = new SmtpSettingsValidator().Validate(null, new SmtpSettings
        {
            Host = host,
            From = from,
            User = user,
            Password = password,
        });

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain(field);
    }

    [Fact]
    public async Task Dispatcher_SendsEmailThroughSmtpChannel_EndToEnd()
    {
        await using var server = new FakeSmtpServer();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Notifications:Smtp:Host"] = "127.0.0.1",
                ["Notifications:Smtp:Port"] = server.Port.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["Notifications:Smtp:Security"] = "None",
                ["Notifications:Smtp:From"] = "noreply@school.example",
            })
            .Build();
        var services = new ServiceCollection();
        services.AddStangaNetLibNotifications();
        services.AddStangaNetLibNotificationsSmtp(configuration);
        await using var provider = services.BuildServiceProvider();

        var result = await provider.GetRequiredService<INotificationSender>().SendAsync(new NotificationRequest
        {
            RecipientId = "u-1",
            RecipientAddress = "anna@example.org",
            Channel = NotificationChannel.Email,
            Subject = "Benvenuta",
            Body = "Il tuo account è attivo.",
        });

        result.IsSuccess.Should().BeTrue();
        server.Messages.Should().ContainSingle().Which.Should().Contain("Subject: Benvenuta");
    }

    [Fact]
    public void Registration_InvalidSettings_FailsOnResolve()
    {
        var services = new ServiceCollection();
        services.AddStangaNetLibNotificationsSmtp(s => s.Host = "smtp");
        using var provider = services.BuildServiceProvider();

        var act = () => provider.GetRequiredService<IOptions<SmtpSettings>>().Value;

        act.Should().Throw<OptionsValidationException>().Which.Message.Should().Contain("From");
    }

    private static int UnusedPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
