using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Interfaces;
using System.Threading.Tasks;

namespace OrderManagement.API.Controllers.V1;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reports")]
public class ReportsController : ControllerBase
{
    private readonly IOrderQueryService _queryService;

    public ReportsController(IOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var stats = await _queryService.GetDashboardStatsAsync();
        return Ok(stats);
    }
}
