using OrderManagement.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace OrderManagement.Infrastructure.Services;

public class PaymentFactory : IPaymentFactory
{
    private readonly IServiceProvider _serviceProvider;

    public PaymentFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IPaymentService CreatePaymentService(string method)
    {
        return method.ToLower() switch
        {
            "creditcard" => _serviceProvider.GetRequiredService<CreditCardPaymentService>(),
            "paypal" => _serviceProvider.GetRequiredService<PayPalPaymentService>(),
            _ => throw new ArgumentException($"Método de pago '{method}' no soportado.")
        };
    }
}
