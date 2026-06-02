using SolidShopDemo.Models;

namespace SolidShopDemo.Payments;

public interface IPaymentMethod
{
    bool Supports(string paymentType);
    string Pay(Order order, decimal amount);
}
