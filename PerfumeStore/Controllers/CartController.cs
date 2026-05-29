using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET /Cart
    public IActionResult Index()
    {
        var items = _cartService.GetItems(HttpContext.Session);
        ViewData["Total"] = _cartService.GetTotal(HttpContext.Session);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, CancellationToken ct = default)
    {
        await _cartService.AddAsync(HttpContext.Session, productId, quantity, ct);
        // Send the user back to the page they came from (Products page)
        return Redirect(Request.Headers["Referer"].ToString() is var r && !string.IsNullOrEmpty(r)
            ? r : Url.Action("Index", "Products")!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity)
    {
        _cartService.UpdateQuantity(HttpContext.Session, productId, quantity);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        _cartService.Remove(HttpContext.Session, productId);
        return RedirectToAction(nameof(Index));
    }
}