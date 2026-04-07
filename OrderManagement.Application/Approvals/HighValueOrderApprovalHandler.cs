using OrderManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace OrderManagement.Application.Approvals;

public class HighValueOrderApprovalHandler : ApprovalHandlerBase
{
    private readonly ILogger<HighValueOrderApprovalHandler> _logger;

    public HighValueOrderApprovalHandler(ILogger<HighValueOrderApprovalHandler> logger)
    {
        _logger = logger;
    }

    public override async Task<bool> ProcessAsync(Order order)
    {
        decimal total = 0;
        foreach (var item in order.Items)
        {
            total += item.Quantity * item.UnitPrice;
        }

        if (total > 10000)
        {
            _logger.LogWarning("Orden #{OrderId} de alto valor (${Total}) requiere aprobación manual del Manager.", order.Id, total);
            // En un sistema real, aquí marcaríamos la orden como "AwaitingApproval"
            // Por ahora, simulamos que requiere un paso extra (pero permitimos continuar con un flag o aviso)
            return false; 
        }

        return await base.ProcessAsync(order);
    }
}
