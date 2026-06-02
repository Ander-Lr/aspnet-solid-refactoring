using SolidShopDemo.Models;
using SolidShopDemo.Services;

namespace SolidShopDemo.Repositories;

// PROBLEMA SOLID:
// Esta clase implementa una interfaz demasiado grande y termina obligada a
// exponer métodos que no necesita para su función real.
//
// PISTA PARA CORREGIR:
// Separar contratos de repositorio, validación y notificación en interfaces más pequeñas.
//
// NO CORREGIR TODAVÍA:
// El error de segregación queda visible para el análisis en clase.
public class FakeOrderRepository : IOrderRepository
{
    private static readonly List<Order> Orders = new()
    {
        new Order
        {
            Id = 1,
            CustomerName = "Ana Vera",
            ProductName = "Laptop",
            Total = 850.00m,
            Status = "Pendiente",
            PaymentType = "VISA"
        },
        new Order
        {
            Id = 2,
            CustomerName = "Luis Mora",
            ProductName = "Mouse",
            Total = 25.00m,
            Status = "Pendiente",
            PaymentType = "PAYPAL"
        },
        new Order
        {
            Id = 3,
            CustomerName = "Carla Ruiz",
            ProductName = "Teclado",
            Total = 45.00m,
            Status = "Pendiente",
            PaymentType = "TRANSFERENCIA"
        }
    };

    public IEnumerable<Order> GetAll()
    {
        return Orders;
    }

    public Order? GetById(int id)
    {
        return Orders.FirstOrDefault(order => order.Id == id);
    }

    public void SaveOrder(Order order)
    {
        var existingOrder = GetById(order.Id);

        if (existingOrder is null)
        {
            Orders.Add(order);
            return;
        }

        existingOrder.CustomerName = order.CustomerName;
        existingOrder.ProductName = order.ProductName;
        existingOrder.Total = order.Total;
        existingOrder.Status = order.Status;
        existingOrder.PaymentType = order.PaymentType;
    }

    public void DeleteOrder(int id)
    {
        var order = GetById(id);
        if (order is not null)
        {
            Orders.Remove(order);
        }
    }
}
