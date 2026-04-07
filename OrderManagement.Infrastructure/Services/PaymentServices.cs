using OrderManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace OrderManagement.Infrastructure.Services;

public class CreditCardPaymentService : IPaymentService
{
    private readonly ILogger<CreditCardPaymentService> _logger;
    public CreditCardPaymentService(ILogger<CreditCardPaymentService> logger) => _logger = logger;

    public async Task<bool> ProcessPaymentAsync(decimal amount)
    {
        _logger.LogInformation("Procesando pago de ${Amount} con Tarjeta de Crédito...", amount);
        await Task.Delay(100); // Simulando red
        return true;
    }
}

public class PayPalPaymentService : IPaymentService
{
    private readonly ILogger<PayPalPaymentService> _logger;
    public PayPalPaymentService(ILogger<PayPalPaymentService> logger) => _logger = logger;

    public async Task<bool> ProcessPaymentAsync(decimal amount)
    {
        _logger.LogInformation("Procesando pago de ${Amount} con PayPal...", amount);
        await Task.Delay(150); // Simulando API externa
        return true;
    }
}
