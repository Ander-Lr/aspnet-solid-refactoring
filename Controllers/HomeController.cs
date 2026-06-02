using Microsoft.AspNetCore.Mvc;
using SolidShopDemo.Services;

namespace SolidShopDemo.Controllers;

public class HomeController : Controller
{
    private readonly OrderService orderService;

    public HomeController(OrderService orderService)
    {
        this.orderService = orderService;
    }

    public IActionResult Index()
    {
        ViewBag.Message = TempData["Message"];
        return View(orderService.GetOrders());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ProcessPayment(int id)
    {
        TempData["Message"] = orderService.ProcessPayment(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SendNotification(int id)
    {
        TempData["Message"] = orderService.SendNotification(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
