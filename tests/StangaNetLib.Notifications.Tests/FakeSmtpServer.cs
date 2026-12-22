using System.Net;
using System.Net.Sockets;
using System.Text;

namespace StangaNetLib.Notifications.Tests;

/// <summary>
/// Minimal plain-text SMTP server on loopback: EHLO, AUTH PLAIN, MAIL, RCPT, DATA, QUIT.
/// Captures each message's raw DATA so tests can assert what was sent. Never offers STARTTLS.
/// </summary>
internal sealed class FakeSmtpServer : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly bool _offerAuth;
    private readonly Task _loop;

    public FakeSmtpServer(bool offerAuth = false)
    {
        _offerAuth = offerAuth;
        _listener.Start();
        _loop = Task.Run(AcceptLoopAsync);
    }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public List<string> Messages { get; } = [];

    public List<string> Recipients { get; } = [];

    public string? AuthenticatedUser { get; private set; }

    public string? AuthenticatedPassword { get; private set; }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener.Stop();
        try
        {
            await _loop;
        }
        catch (Exception)
        {
            // Listener stopped.
        }

        _stop.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            using var client = await _listener.AcceptTcpClientAsync(_stop.Token);
            await using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII);
            await using var writer = new StreamWriter(stream, Encoding.ASCII) { NewLine = "\r\n", AutoFlush = true };
            await HandleSessionAsync(reader, writer);
        }
    }

    private async Task HandleSessionAsync(StreamReader reader, StreamWriter writer)
    {
        await writer.WriteLineAsync("220 fake.smtp ESMTP");
        while (await reader.ReadLineAsync(_stop.Token) is { } line)
        {
            var command = line.Split(' ', 2)[0].ToUpperInvariant();
            switch (command)
            {
                case "EHLO":
                case "HELO":
                    if (_offerAuth)
                    {
                        await writer.WriteLineAsync("250-fake.smtp");
                        await writer.WriteLineAsync("250 AUTH PLAIN");
                    }
                    else
                    {
                        await writer.WriteLineAsync("250 fake.smtp");
                    }

                    break;
                case "AUTH":
                    var parts = Encoding.UTF8.GetString(Convert.FromBase64String(line.Split(' ')[2])).Split('\0');
                    AuthenticatedUser = parts[1];
                    AuthenticatedPassword = parts[2];
                    await writer.WriteLineAsync("235 2.7.0 Authentication successful");
                    break;
                case "MAIL":
                    await writer.WriteLineAsync("250 2.1.0 OK");
                    break;
                case "RCPT":
                    lock (Recipients)
                        Recipients.Add(line);
                    await writer.WriteLineAsync("250 2.1.5 OK");
                    break;
                case "DATA":
                    await writer.WriteLineAsync("354 End data with <CR><LF>.<CR><LF>");
                    var data = new StringBuilder();
                    while (await reader.ReadLineAsync(_stop.Token) is { } dataLine && dataLine != ".")
                        data.AppendLine(dataLine);
                    lock (Messages)
                        Messages.Add(data.ToString());
                    await writer.WriteLineAsync("250 2.0.0 Queued");
                    break;
                case "QUIT":
                    await writer.WriteLineAsync("221 2.0.0 Bye");
                    return;
                default:
                    await writer.WriteLineAsync("250 OK");
                    break;
            }
        }
    }
}
