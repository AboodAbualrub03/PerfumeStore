using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // GET /Products?searchTerm=...&categoryId=...&gender=...
    public async Task<IActionResult> Index(
        string? searchTerm, int? categoryId, string? gender, CancellationToken ct)
    {
        var model = await _productService.GetProductListAsync(searchTerm, categoryId, gender, ct);
        return View(model);
    }
}