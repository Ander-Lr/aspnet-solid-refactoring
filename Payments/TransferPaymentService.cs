using SolidShopDemo.Models;

namespace SolidShopDemo.Payments;

public class TransferPaymentService : IPaymentMethod
{
    public bool Supports(string paymentType) => paymentType == "TRANSFERENCIA";

    public string Pay(Order order, decimal amount)
    {
        return $"Transferencia bancaria simulada por {amount:C} para el pedido #{order.Id}.";
    }
}
