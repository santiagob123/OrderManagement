using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tables")]
public class TablesV1Controller : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TablesV1Controller(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTables()
    {
        var tables = await _context.Tables
            .OrderBy(t => t.Number)
            .Select(t => new {
                t.Id,
                t.Number,
                t.Name,
                Status = _context.Orders.Any(o => o.TableId == t.Id && o.Status == OrderManagement.Domain.Entities.OrderStatus.Shipped) ? 2 :
                         _context.Orders.Any(o => o.TableId == t.Id && o.Status != OrderManagement.Domain.Entities.OrderStatus.Cancelled && o.Status != OrderManagement.Domain.Entities.OrderStatus.Paid) ? 1 : 0
            })
            .ToListAsync();

        return Ok(tables);
    }
}
