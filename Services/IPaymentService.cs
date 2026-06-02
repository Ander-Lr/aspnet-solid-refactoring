using SolidShopDemo.Models;

namespace SolidShopDemo.Services;

public interface IPaymentService
{
    string ProcessPayment(Order order, decimal amount);
}
