using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Approvals;

public interface IApprovalHandler
{
    IApprovalHandler SetNext(IApprovalHandler handler);
    Task<bool> ProcessAsync(Order order);
}

public abstract class ApprovalHandlerBase : IApprovalHandler
{
    private IApprovalHandler? _nextHandler;

    public IApprovalHandler SetNext(IApprovalHandler handler)
    {
        _nextHandler = handler;
        return handler;
    }

    public virtual async Task<bool> ProcessAsync(Order order)
    {
        if (_nextHandler != null)
        {
            return await _nextHandler.ProcessAsync(order);
        }

        return true; // Si no hay más manejadores, se considera aprobado por defecto
    }
}
