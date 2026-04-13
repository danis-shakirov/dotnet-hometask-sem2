using EmailNotifications;
using Microsoft.EntityFrameworkCore;
using WebApi;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Services.AddOpenApi();
builder.Services.AddEmailNotifications(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddStackExchangeRedisCache(opt =>
    opt.Configuration = builder.Configuration.GetConnectionString("Redis"));

builder.Services.AddTransient<CacheService>();
builder.Services.AddTransient<UserService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await ctx.Database.EnsureCreatedAsync();
}

app.MapOpenApi();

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

// GET /users/{id}
app.MapGet("/users/{id:int}", async (int id, UserService userService, CancellationToken ct) =>
{
    var user = await userService.GetByIdAsync(id, ct);
    return user is null ? Results.NotFound() : Results.Ok(user);
});

app.Run();

record RecipientInfo(string Email, string Name);

record SendEmailRequest(List<RecipientInfo> Recipients, string Subject, string Body);
