namespace OrderManagement.Application.Messaging.Messages;

public record OrderCreatedIntegrationEvent
{
    public int OrderId { get; init; }
    public string CustomerEmail { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public int? TableId { get; init; }
}
