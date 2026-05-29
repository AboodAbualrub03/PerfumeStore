using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        // Show the latest 4 products as "featured"
        var model = await _productService.GetProductListAsync(ct: ct);
        var featured = model.Products.Take(4);
        return View(featured);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}