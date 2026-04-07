namespace OrderManagement.Application.Interfaces;

public interface IPaymentService
{
    Task<bool> ProcessPaymentAsync(decimal amount);
}

public interface IPaymentFactory
{
    IPaymentService CreatePaymentService(string method);
}
