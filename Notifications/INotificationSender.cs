using SolidShopDemo.Models;

namespace SolidShopDemo.Notifications;

public interface INotificationSender
{
    string Send(Order order);
}
