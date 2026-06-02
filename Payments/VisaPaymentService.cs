using SolidShopDemo.Models;

namespace SolidShopDemo.Payments;

public class VisaPaymentService : IPaymentMethod
{
    public bool Supports(string paymentType) => paymentType == "VISA";

    public string Pay(Order order, decimal amount)
    {
        return $"Pago VISA aprobado por {amount:C} para el pedido #{order.Id}.";
    }
}
