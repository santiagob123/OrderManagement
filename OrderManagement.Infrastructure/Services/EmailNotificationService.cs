using Microsoft.Extensions.Logging;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Infrastructure.Services;

public class EmailNotificationService : INotificationService
{
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(ILogger<EmailNotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string to, string message)
    {
        _logger.LogInformation("[Email] Enviando a {To}: {Message}", to, message);
        return Task.CompletedTask;
    }
}
