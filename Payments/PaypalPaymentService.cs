using SolidShopDemo.Models;

namespace SolidShopDemo.Payments;

public class PaypalPaymentService : IPaymentMethod
{
    public bool Supports(string paymentType) => paymentType == "PAYPAL";

    public string Pay(Order order, decimal amount)
    {
        return $"Pago PAYPAL simulado por {amount:C} para el pedido #{order.Id}.";
    }
}
