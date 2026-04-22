using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Commands.AddCustomer;
using OrderManagement.Application.Queries.GetCustomerByPhone;

namespace OrderManagement.API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customers")]
public class CustomersV1Controller : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersV1Controller(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("search/{phone}")]
    public async Task<IActionResult> GetByPhone(string phone)
    {
        var customer = await _mediator.Send(new GetCustomerByPhoneQuery(phone));
        if (customer == null) return NotFound(new { message = "Cliente no encontrado" });
        return Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> AddCustomer([FromBody] AddCustomerV1Request request)
    {
        var command = new AddCustomerCommand(request.FirstName, request.LastName, request.Phone, request.Email);
        var customer = await _mediator.Send(command);
        return Ok(customer);
    }
}

public record AddCustomerV1Request(string FirstName, string LastName, string Phone, string Email = "");
