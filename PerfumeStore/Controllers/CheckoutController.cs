using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Models.Entities;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Controllers;

[Authorize] // must be signed in to checkout
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(
        ICartService cartService,
        IOrderService orderService,
        UserManager<ApplicationUser> userManager)
    {
        _cartService = cartService;
        _orderService = orderService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = _cartService.GetItems(HttpContext.Session);
        if (items.Count == 0)
            return RedirectToAction("Index", "Cart");

        // Pre-fill with the user's saved info
        var user = await _userManager.GetUserAsync(User);
        var model = new CheckoutViewModel
        {
            ShippingName = user?.FullName ?? string.Empty,
            ShippingAddress = user?.Address ?? string.Empty,
            Items = items,
            Total = _cartService.GetTotal(HttpContext.Session)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model, CancellationToken ct)
    {
        var items = _cartService.GetItems(HttpContext.Session);
        if (items.Count == 0)
            return RedirectToAction("Index", "Cart");

        // Re-populate the display data in case of validation failure
        model.Items = items;
        model.Total = _cartService.GetTotal(HttpContext.Session);

        if (!ModelState.IsValid)
            return View(model);

        var userId = _userManager.GetUserId(User)!;

        try
        {
            var orderId = await _orderService.CreateOrderAsync(userId, model, items, ct);
            _cartService.Clear(HttpContext.Session);
            return RedirectToAction(nameof(Confirmation), new { id = orderId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id, CancellationToken ct)
    {
        var userId = _userManager.GetUserId(User)!;
        var order = await _orderService.GetDetailsAsync(id, userId, ct);
        if (order is null) return NotFound();
        return View(order);
    }
}