using Microsoft.Extensions.Logging;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Infrastructure.Services;

public class WhatsAppNotificationService : INotificationService
{
    private readonly ILogger<WhatsAppNotificationService> _logger;

    public WhatsAppNotificationService(ILogger<WhatsAppNotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string to, string message)
    {
        // En una implementación real con API de Meta/Twilio, aquí se haría el POST.
        // Por ahora, generamos el log y la lógica de negocio para el enlace universal.
        _logger.LogInformation("[WhatsApp] Mensaje preparado para {To}: {Message}", to, message);
        return Task.CompletedTask;
    }

    public string GenerateWhatsAppLink(string phone, string message)
    {
        // Limpiar el teléfono de caracteres no numéricos
        var cleanPhone = new string(phone.Where(char.IsDigit).ToArray());
        
        // Formatear el mensaje para URL
        var encodedMsg = Uri.EscapeDataString(message);
        
        return $"https://wa.me/{cleanPhone}?text={encodedMsg}";
    }
}
