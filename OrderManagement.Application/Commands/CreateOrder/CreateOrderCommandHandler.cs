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
