namespace EmailNotifications;

public sealed class SmtpSettings
{
    public const string SectionName = "SmtpSettings";

    public string Host { get; init; } = string.Empty;
    public int Port { get; init; } = 587;
    public bool UseSsl { get; init; } = false;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FromAddress { get; init; } = string.Empty;
    public string FromDisplayName { get; init; } = string.Empty;

    /// <summary>Delay in milliseconds between emails in a bulk send.</summary>
    public int DelayBetweenEmailsMs { get; init; } = 500;
}
