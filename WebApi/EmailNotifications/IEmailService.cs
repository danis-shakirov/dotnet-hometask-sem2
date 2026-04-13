namespace EmailNotifications;

public interface IEmailService
{
    /// <summary>
    /// Sends one email per message with a configurable delay between each send.
    /// Reuses a single SMTP connection for the entire batch.
    /// </summary>
    Task SendBulkAsync(IEnumerable<EmailMessage> messages, CancellationToken cancellationToken = default);

    /// <summary>Sends a single email immediately.</summary>
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
