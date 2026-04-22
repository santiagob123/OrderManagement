using MediatR;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace OrderManagement.Application.Commands.MarkOrderReady;

public class MarkOrderReadyCommandHandler : IRequestHandler<MarkOrderReadyCommand, Order>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkOrderReadyCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Order> Handle(MarkOrderReadyCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId);
        
        if (order == null)
            throw new Exception("Orden no encontrada");

        order.MarkAsShipped();
        
        await _unitOfWork.CommitAsync();

        return order;
    }
}
