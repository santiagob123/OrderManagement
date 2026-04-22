using MediatR;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Application.Commands.PayOrder;

public class PayOrderCommandHandler : IRequestHandler<PayOrderCommand, Order>
{
    private readonly IUnitOfWork _unitOfWork;

    public PayOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Order> Handle(PayOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId);
        if (order == null) throw new Exception("Orden no encontrada");

        var customer = await _unitOfWork.Customers.GetByIdAsync(order.CustomerId);
        if (customer != null && request.PointsToRedeem > 0)
        {
            if (customer.PointsBalance < request.PointsToRedeem)
                throw new Exception($"Saldo de puntos insuficiente ({customer.PointsBalance})");

            // Canje: 1 punto = $1 COP (Proporcional a la regla de $50=1pt)
            decimal discount = request.PointsToRedeem; 
            order.ApplyLoyaltyDiscount(request.PointsToRedeem, discount);
            customer.PointsBalance -= request.PointsToRedeem;
        }

        order.MarkAsPaid(request.PaymentMethod);

        // Ganancia: 1 punto por cada $50 COP pagados (efectivo/tarjeta)
        if (customer != null)
        {
            int earnedPoints = (int)(order.TotalAmount / 50);
            customer.PointsBalance += earnedPoints;
            _unitOfWork.Customers.Update(customer);
        }
        
        await _unitOfWork.CommitAsync();
        return order;
    }
}
