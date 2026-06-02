using SolidShopDemo.Models;
using SolidShopDemo.Repositories;

namespace SolidShopDemo.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IValidationService _validationService;
    private readonly IPaymentService _paymentService;
    private readonly INotificationService _notificationService;
    private readonly ILoggerService _loggerService;

    public OrderService(
        IOrderRepository orderRepository,
        IValidationService validationService,
        IPaymentService paymentService,
        INotificationService notificationService,
        ILoggerService loggerService)
    {
        _orderRepository = orderRepository;
        _validationService = validationService;
        _paymentService = paymentService;
        _notificationService = notificationService;
        _loggerService = loggerService;
    }

    public IEnumerable<Order> GetOrders()
    {
        return _orderRepository.GetAll();
    }

    public string ProcessPayment(int id)
    {
        var order = _orderRepository.GetById(id);

        if (order is null)
        {
            return $"No se encontró el pedido #{id}.";
        }

        if (!_validationService.ValidateOrder(order))
        {
            return $"El pedido #{id} no es válido para procesar pago.";
        }

        var amount = order.Total;
        
        string paymentMessage = _paymentService.ProcessPayment(order, amount);

        order.Status = "Pagado";
        _orderRepository.SaveOrder(order);
        _loggerService.SaveLog($"Pago procesado para el pedido #{order.Id} con {order.PaymentType}.");

        return $"{paymentMessage} Estado actualizado a {order.Status}.";
    }

    public string SendNotification(int id)
    {
        return _notificationService.SendNotification(id);
    }
}
