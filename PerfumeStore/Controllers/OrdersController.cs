using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Models.Entities;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(IOrderService orderService, UserManager<ApplicationUser> userManager)
    {
        _orderService = orderService;
        _userManager = userManager;
    }

    // GET /Orders → my orders list
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User)!;
        var orders = await _orderService.GetMyOrdersAsync(userId, ct);
        return View(orders);
    }

    // GET /Orders/Details/5 → my order details (with auth check inside service)
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User)!;
        var order = await _orderService.GetDetailsAsync(id, userId, ct);
        if (order is null) return NotFound();
        return View(order);
    }
}