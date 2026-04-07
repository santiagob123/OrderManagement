using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderBuilder _orderBuilder;
    private readonly INotificationFactory _notificationFactory;

    public OrderService(
        IUnitOfWork unitOfWork, 
        IOrderBuilder orderBuilder, 
        INotificationFactory notificationFactory)
    {
        _unitOfWork = unitOfWork;
        _orderBuilder = orderBuilder;
        _notificationFactory = notificationFactory;
    }

    public async Task<Order> CreateOrderAsync(int customerId, IEnumerable<(string ProductName, int Quantity, decimal UnitPrice)> items)
    {
        // 1. Obtener el cliente para saber su preferencia de notificación (simulado)
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
        if (customer == null) throw new ArgumentException("Cliente no existe");

        // 2. Construir la orden usando el Builder
        _orderBuilder.SetCustomer(customerId);
        foreach (var item in items)
        {
            _orderBuilder.AddItem(item.ProductName, item.Quantity, item.UnitPrice);
        }
        var order = _orderBuilder.Build();

        // 3. Persistir usando UoW
        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.CommitAsync();

        // 4. Notificar usando la Factory (Simulamos que si el email contiene 'sms' prefiere SMS, sino Email)
        string notificationType = customer.Email.Contains("sms") ? "sms" : "email";
        var notificationService = _notificationFactory.Create(notificationType);
        await notificationService.SendNotificationAsync(customer.Email, $"Tu orden #{order.Id} ha sido creada.");

        return order;
    }
}
