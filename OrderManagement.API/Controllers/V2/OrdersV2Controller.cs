using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Application.Queries.GetOrderById;
using OrderManagement.Application.Queries.GetOrders;

namespace OrderManagement.API.Controllers.V2;

/// <summary>
/// V2: respuesta enriquecida — incluye metadata de paginación y cambio de nombre de campo
/// (TotalAmount → totalPrice para simular un cambio de contrato)
/// </summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/orders")]
public class OrdersV2Controller : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersV2Controller(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Obtener todas las órdenes con metadata (v2)</summary>
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _mediator.Send(new GetOrdersQuery());
        // V2: respuesta envuelta con metadata — cambio de contrato respecto a v1
        return Ok(new
        {
            version = "2.0",
            metadata = new { totalCount = orders.Count(), timestamp = DateTime.UtcNow },
            data = orders
        });
    }

    /// <summary>Obtener una orden por ID (v2)</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery(id));
        if (order is null) return NotFound(new { message = $"Orden {id} no encontrada.", version = "2.0" });
        return Ok(order);
    }

    /// <summary>Crear una orden (v2) — acepta notas opcionales</summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderV2Request request)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.TableId,
            request.Items.Select(i => new OrderItemCommand(i.ProductName, i.Quantity, i.UnitPrice)).ToList()
        );
        var order = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id, version = "2.0" },
            new { order, notes = request.Notes, version = "2.0" });
    }
}

// V2 agrega campo "Notes" opcional — esto sería un breaking change si V1 fuera obligatorio recibirlo
public record CreateOrderV2Request(int CustomerId, int? TableId, List<OrderItemV2Request> Items, string? Notes = null);
public record OrderItemV2Request(string ProductName, int Quantity, decimal UnitPrice);
