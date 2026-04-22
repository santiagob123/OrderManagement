using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Commands.MarkOrderReady;
using OrderManagement.Application.Queries.GetOrderById;
using OrderManagement.Application.Queries.GetOrders;
using OrderManagement.Application.Queries.GetOrders;
using Microsoft.AspNetCore.SignalR;
using OrderManagement.API.Hubs;

namespace OrderManagement.API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/orders")]
public class OrdersV1Controller : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly OrderManagement.Infrastructure.Services.WhatsAppNotificationService _whatsAppService;

    public OrdersV1Controller(
        IMediator mediator, 
        IHubContext<OrderHub> hubContext,
        OrderManagement.Infrastructure.Services.WhatsAppNotificationService whatsAppService)
    {
        _mediator = mediator;
        _hubContext = hubContext;
        _whatsAppService = whatsAppService;
    }

    [HttpGet("{id}/whatsapp-link")]
    public async Task<IActionResult> GetWhatsAppLink(int id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id));
        if (order == null) return NotFound();

        // Construir mensaje profesional
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"*🧾 COMPROBANTE DE PAGO*");
        sb.AppendLine($"------------------------------");
        sb.AppendLine($"*Orden:* #{order.Id}");
        sb.AppendLine($"*Fecha:* {order.CreatedAt:dd/MM/yyyy}");
        sb.AppendLine($"*Mesa:* {order.TableId}");
        sb.AppendLine($"------------------------------");
        sb.AppendLine($"*Total:* ${order.TotalAmount:N0} COP");
        
        if (order.DiscountAmount > 0)
            sb.AppendLine($"*Descuento:* -${order.DiscountAmount:N0} COP");

        sb.AppendLine($"------------------------------");
        sb.AppendLine($"💎 *Puntos de Lealtad*");
        
        var pointsEarned = (int)(order.TotalAmount / 50);
        if (order.PointsRedeemed > 0)
            sb.AppendLine($"Usados hoy: -{order.PointsRedeemed}");
            
        sb.AppendLine($"Ganados hoy: +{pointsEarned}");
        sb.AppendLine($"------------------------------");
        sb.AppendLine($"¡Gracias por visitarnos! 🍔✨");

        var customerPhone = order.CustomerPhone ?? "0000000000";
        var link = _whatsAppService.GenerateWhatsAppLink(customerPhone, sb.ToString());

        return Ok(new { url = link, message = sb.ToString() });
    }

    /// <summary>Obtener todas las órdenes (v1)</summary>
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _mediator.Send(new GetOrdersQuery());
        return Ok(new { version = "1.0", data = orders });
    }

    /// <summary>Obtener una orden por ID (v1)</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id));
        if (order is null) return NotFound();
        return Ok(order);
    }

    /// <summary>Pagar una orden (v1)</summary>
    [HttpPost("{id}/pay")]
    public async Task<IActionResult> PayOrder(int id, [FromBody] PayOrderV1Request request)
    {
        var command = new OrderManagement.Application.Commands.PayOrder.PayOrderCommand(id, request.PaymentMethod);
        var order = await _mediator.Send(command);
        return Ok(order);
    }

    /// <summary>Marcar orden como lista desde la cocina</summary>
    [HttpPost("{id}/ready")]
    public async Task<IActionResult> MarkOrderReady(int id)
    {
        var order = await _mediator.Send(new MarkOrderReadyCommand(id));
        // Broadcast a SignalR alert that the order is ready
        await _hubContext.Clients.All.SendAsync("OrderReadyNotification", id, order.TableId);
        return Ok(order);
    }

    /// <summary>Crear una orden pública vía QR (Anónimo)</summary>
    [AllowAnonymous]
    [HttpPost("public")]
    public async Task<IActionResult> CreatePublicOrder([FromBody] CreatePublicOrderV1Request request)
    {
        // Forzamos el ID de cliente 1 (Mesa Local) para pedidos anónimos
        var items = request.Items.Select(i => new OrderItemCommand(i.ProductId, i.Quantity)).ToList();
        var command = new CreateOrderCommand(1, request.TableId, items);
        var order = await _mediator.Send(command);
        
        // Notificar a cocina y meseros vía SignalR
        await _hubContext.Clients.All.SendAsync("ReceiveOrderNotification", $"🍔 ¡Nuevo Auto-Pedido en Mesa {request.TableId}!");
        
        return Ok(order);
    }
}

public record CreateOrderV1Request(int CustomerId, int? TableId, List<OrderItemV1Request> Items);
public record CreatePublicOrderV1Request(int TableId, List<OrderItemV1Request> Items);
public record OrderItemV1Request(int ProductId, int Quantity);
public record PayOrderV1Request(string PaymentMethod);
