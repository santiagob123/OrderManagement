using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Queries.GetOrderById;
using OrderManagement.Application.Queries.GetOrders;

namespace OrderManagement.API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/orders")]
public class OrdersV1Controller : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersV1Controller(IMediator mediator)
    {
        _mediator = mediator;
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
}

public record CreateOrderV1Request(int CustomerId, int? TableId, List<OrderItemV1Request> Items);
public record OrderItemV1Request(string ProductName, int Quantity, decimal UnitPrice);
public record PayOrderV1Request(string PaymentMethod);
