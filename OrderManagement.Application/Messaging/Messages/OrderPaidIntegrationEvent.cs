namespace OrderManagement.Application.Messaging.Messages;

public record OrderPaidIntegrationEvent
{
    public int OrderId { get; init; }
    public int? TableId { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
}
