using SolidShopDemo.Models;

namespace SolidShopDemo.Repositories;

public interface IOrderRepository
{
    IEnumerable<Order> GetAll();
    Order? GetById(int id);
    void SaveOrder(Order order);
    void DeleteOrder(int id);
}
