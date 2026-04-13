namespace OrderManagement.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Created,
    Cancelled,
    Shipped,
    AwaitingApproval,
    Paid
}
