using MediatR;
using OrderManagement.Application.Approvals;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Application.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Order>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderBuilder _orderBuilder;
    private readonly HighValueOrderApprovalHandler _approvalHandler;

    public CreateOrderCommandHandler(
        IUnitOfWork unitOfWork,
        IOrderBuilder orderBuilder,
        HighValueOrderApprovalHandler approvalHandler)
    {
        _unitOfWork = unitOfWork;
        _orderBuilder = orderBuilder;
        _approvalHandler = approvalHandler;
    }

    public async Task<Order> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId);
        if (customer == null) throw new Exception("Cliente no encontrado");

        var builder = _orderBuilder.SetCustomer(request.CustomerId);
        foreach (var item in request.Items)
        {
            builder.AddItem(item.ProductName, item.Quantity, item.UnitPrice);
        }

        var order = builder.Build();

        // Chain of Responsibility: Aprobación
        var isApproved = await _approvalHandler.ProcessAsync(order);
        if (!isApproved)
        {
            // En un caso real, esto podría ser un estado "AwaitingApproval"
            // Para el ejercicio, lanzaremos una excepción de negocio
            throw new InvalidOperationException("La orden requiere aprobación manual por superar el límite de valor.");
        }

        await _unitOfWork.Orders.AddAsync(order);
        
        // Registrar el evento de dominio antes del commit (o justo después si usamos dispatch diferido)
        order.MarkAsCreated();

        await _unitOfWork.CommitAsync();

        return order;
    }
}
