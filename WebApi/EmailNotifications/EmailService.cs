using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EmailNotifications;

internal sealed class EmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<EmailService> _logger;
    private readonly string _templateHtml;

    public EmailService(IOptions<SmtpSettings> options, ILogger<EmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;
        _templateHtml = LoadEmbeddedTemplate();
    }

    public async Task SendBulkAsync(
        IEnumerable<EmailMessage> messages,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateConnectedClientAsync(cancellationToken);
        bool first = true;

        foreach (var message in messages)
        {
            if (!first && _settings.DelayBetweenEmailsMs > 0)
                await Task.Delay(_settings.DelayBetweenEmailsMs, cancellationToken);

            await SendCoreAsync(client, message, cancellationToken);
            first = false;
        }

        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    public async Task SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateConnectedClientAsync(cancellationToken);
        await SendCoreAsync(client, message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    private async Task SendCoreAsync(
        SmtpClient client,
        EmailMessage message,
        CancellationToken cancellationToken)
    {
        var mime = BuildMimeMessage(message);
        _logger.LogInformation("Sending email to {Recipient}", message.RecipientEmail);
        await client.SendAsync(mime, cancellationToken);
    }

    private async Task<SmtpClient> CreateConnectedClientAsync(CancellationToken cancellationToken)
    {
        var client = new SmtpClient();
        var secureOption = _settings.UseSsl
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;
        await client.ConnectAsync(_settings.Host, _settings.Port, secureOption, cancellationToken);
        await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
        return client;
    }

    private MimeMessage BuildMimeMessage(EmailMessage message)
    {
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(_settings.FromDisplayName, _settings.FromAddress));
        mime.To.Add(new MailboxAddress(message.RecipientName, message.RecipientEmail));
        mime.Subject = message.Subject;

        string html = message.UseTemplate
            ? _templateHtml
                .Replace("{{Subject}}", message.Subject)
                .Replace("{{RecipientName}}", message.RecipientName)
                .Replace("{{Body}}", message.BodyContent)
            : message.BodyContent;

        mime.Body = new TextPart("html") { Text = html };
        return mime;
    }

    private static string LoadEmbeddedTemplate()
    {
        var assembly = typeof(EmailService).Assembly;
        using var stream = assembly.GetManifestResourceStream(
            "EmailNotifications.Templates.DefaultEmail.html")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
