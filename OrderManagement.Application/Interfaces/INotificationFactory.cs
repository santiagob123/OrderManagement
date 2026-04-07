namespace OrderManagement.Application.Interfaces;

public interface INotificationFactory
{
    INotificationService Create(string type);
}
