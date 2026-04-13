using EmailNotifications;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Services.AddOpenApi();
builder.Services.AddEmailNotifications(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

// POST /email/send
app.MapPost("/email/send", async (
    SendEmailRequest request,
    IEmailService emailService,
    CancellationToken ct) =>
{
    var messages = request.Recipients.Select(r => new EmailMessage
    {
        RecipientEmail = r.Email,
        RecipientName = r.Name,
        Subject = request.Subject,
        BodyContent = request.Body,
        UseTemplate = true
    });

    await emailService.SendBulkAsync(messages, ct);
    return Results.Ok(new { sent = request.Recipients.Count });
});

app.Run();

record RecipientInfo(string Email, string Name);

record SendEmailRequest(List<RecipientInfo> Recipients, string Subject, string Body);