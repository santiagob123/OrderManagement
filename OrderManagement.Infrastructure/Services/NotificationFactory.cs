using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Infrastructure.Services;

public class NotificationFactory : INotificationFactory
{
    private readonly IServiceProvider _serviceProvider;

    public NotificationFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public INotificationService Create(string type)
    {
        return type.ToLower() switch
        {
            "email" => (INotificationService)_serviceProvider.GetService(typeof(EmailNotificationService))!,
            "sms" => (INotificationService)_serviceProvider.GetService(typeof(SmsNotificationService))!,
            "whatsapp" => (INotificationService)_serviceProvider.GetService(typeof(WhatsAppNotificationService))!,
            _ => throw new ArgumentException("Tipo de notificación no soportado", nameof(type))
        };
    }
}
