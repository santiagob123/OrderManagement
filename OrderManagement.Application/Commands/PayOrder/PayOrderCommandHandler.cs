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
        
        if (order == null)
            throw new Exception("Orden no encontrada");

        order.MarkAsPaid(request.PaymentMethod);
        
        await _unitOfWork.CommitAsync();

        return order;
    }
}
