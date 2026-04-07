using Microsoft.Extensions.Logging;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Infrastructure.Services;

public class SmsNotificationService : INotificationService
{
    private readonly ILogger<SmsNotificationService> _logger;

    public SmsNotificationService(ILogger<SmsNotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string to, string message)
    {
        _logger.LogInformation("[SMS] Enviando a {To}: {Message}", to, message);
        return Task.CompletedTask;
    }
}
