namespace EmailNotifications;

public sealed class EmailMessage
{
    public required string RecipientEmail { get; init; }
    public string RecipientName { get; init; } = string.Empty;
    public required string Subject { get; init; }
    /// <summary>HTML content injected into the template body.</summary>
    public required string BodyContent { get; init; }
    /// <summary>When true, wraps BodyContent in the HTML template. When false, sends BodyContent as-is.</summary>
    public bool UseTemplate { get; init; } = true;
}
