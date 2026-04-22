using Microsoft.AspNetCore.Mvc;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.API.Controllers.V1;

[ApiController]
[Route("api/v1/Products")]
public class ProductsV1Controller : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductsV1Controller(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        var products = await _unitOfWork.Products.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("instock")]
    public async Task<ActionResult<IEnumerable<Product>>> GetInStock()
    {
        var products = await _unitOfWork.Products.GetInStockAsync();
        return Ok(products);
    }

    [HttpPost("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return NotFound();

        product.Stock = request.NewStock;
        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.CompleteAsync();

        return Ok(product);
    }
}

public record UpdateStockRequest(int NewStock);
