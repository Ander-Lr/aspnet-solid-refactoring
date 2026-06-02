using SolidShopDemo.Notifications;
using SolidShopDemo.Repositories;

namespace SolidShopDemo.Services;

public class NotificationService : INotificationService
{
    private readonly IEnumerable<INotificationSender> _notificationSenders;
    private readonly IOrderRepository _orderRepository;
    private readonly ILoggerService _loggerService;

    public NotificationService(
        IEnumerable<INotificationSender> notificationSenders, 
        IOrderRepository orderRepository,
        ILoggerService loggerService)
    {
        _notificationSenders = notificationSenders;
        _orderRepository = orderRepository;
        _loggerService = loggerService;
    }

    public string SendNotification(int id)
    {
        var order = _orderRepository.GetById(id);

        if (order is null)
        {
            return $"No se encontró el pedido #{id}.";
        }

        var messages = new List<string>();
        foreach (var sender in _notificationSenders)
        {
            messages.Add(sender.Send(order));
        }

        order.Status = "Notificado";
        _orderRepository.SaveOrder(order);
        _loggerService.SaveLog($"Notificación enviada para el pedido #{order.Id}.");

        return $"{string.Join(" ", messages)} Estado actualizado a {order.Status}.";
    }
}
