using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmailNotifications;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers IEmailService and binds SmtpSettings from configuration.
    /// Usage: builder.Services.AddEmailNotifications(builder.Configuration)
    /// </summary>
    public static IServiceCollection AddEmailNotifications(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
        services.AddTransient<IEmailService, EmailService>();
        return services;
    }
}
