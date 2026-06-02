using SolidShopDemo.Models;

namespace SolidShopDemo.Services;

public interface IValidationService
{
    bool ValidateOrder(Order order);
}
