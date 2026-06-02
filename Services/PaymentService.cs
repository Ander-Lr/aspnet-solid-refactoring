using SolidShopDemo.Models;
using SolidShopDemo.Payments;

namespace SolidShopDemo.Services;

public class PaymentService : IPaymentService
{
    private readonly IEnumerable<IPaymentMethod> _paymentMethods;

    public PaymentService(IEnumerable<IPaymentMethod> paymentMethods)
    {
        _paymentMethods = paymentMethods;
    }

    public string ProcessPayment(Order order, decimal amount)
    {
        var method = _paymentMethods.FirstOrDefault(p => p.Supports(order.PaymentType));
        if (method is null)
        {
            return $"Método de pago desconocido o no soportado para el pedido #{order.Id}.";
        }

        return method.Pay(order, amount);
    }
}
