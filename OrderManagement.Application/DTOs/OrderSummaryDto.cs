namespace OrderManagement.Application.DTOs;

public class OrderSummaryDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? TableId { get; set; }
    public string ItemsSummary { get; set; } = string.Empty;
}
