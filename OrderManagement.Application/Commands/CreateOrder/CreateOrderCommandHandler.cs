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
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null) throw new Exception($"Producto con ID {item.ProductId} no encontrado");

            // Añadir a la orden con el precio actual del producto (Snapshot)
            builder.AddItem(product.Name, item.Quantity, product.UnitPrice);
            
            // Lógica de Stock
            product.ReduceStock(item.Quantity);
        }

        var order = builder.Build();
        
        if (request.TableId.HasValue)
        {
            order.SetTable(request.TableId.Value);
        }

        // Chain of Responsibility: Aprobación
        var isApproved = await _approvalHandler.ProcessAsync(order);
        
        await _unitOfWork.Orders.AddAsync(order);
        
        if (!isApproved)
        {
            order.MarkAsAwaitingApproval();
        }
        else
        {
            order.MarkAsCreated();
        }

        await _unitOfWork.CommitAsync();

        return order;
    }
}
