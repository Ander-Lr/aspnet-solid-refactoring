using SolidShopDemo.Models;

namespace SolidShopDemo.Services;

public class ValidationService : IValidationService
{
    public bool ValidateOrder(Order order)
    {
        if (order.Id <= 0)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(order.CustomerName))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(order.ProductName))
        {
            return false;
        }

        if (order.Total <= 0)
        {
            return false;
        }

        return true;
    }
}
