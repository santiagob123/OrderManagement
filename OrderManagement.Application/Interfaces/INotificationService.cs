namespace OrderManagement.Application.Interfaces;

public interface INotificationService
{
    Task SendNotificationAsync(string to, string message);
}
