using SolidShopDemo.Models;

namespace SolidShopDemo.Notifications;

public class EmailNotification : INotificationSender
{
    public string Send(Order order)
    {
        return $"Correo enviado al cliente {order.CustomerName} sobre el pedido #{order.Id}.";
    }
}
