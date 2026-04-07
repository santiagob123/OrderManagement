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

    /// <summary>Crear una orden (v1)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderV1Request request)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.Items.Select(i => new OrderItemCommand(i.ProductName, i.Quantity, i.UnitPrice)).ToList()
        );
        var order = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id, version = "1.0" }, order);
    }
}

public record CreateOrderV1Request(int CustomerId, List<OrderItemV1Request> Items);
public record OrderItemV1Request(string ProductName, int Quantity, decimal UnitPrice);
