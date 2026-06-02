using SolidShopDemo.Models;

namespace SolidShopDemo.Notifications;

public class SmsNotification : INotificationSender
{
    public string Send(Order order)
    {
        return $"SMS enviado al teléfono de {order.CustomerName} sobre el pedido #{order.Id}.";
    }
}
