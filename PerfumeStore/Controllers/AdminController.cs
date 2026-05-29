using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfumeStore.Models.Enums;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IAdminProductService _productService;
    private readonly IFileService _fileService;
    private readonly IAdminDashboardService _dashboardService;
    private readonly IOrderService _orderService;

    public AdminController(
        IAdminProductService productService,
        IFileService fileService,
        IAdminDashboardService dashboardService,
        IOrderService orderService)
    {
        _productService = productService;
        _fileService = fileService;
        _dashboardService = dashboardService;
        _orderService = orderService;
    }

    // ── Overview (new landing) ──
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = await _dashboardService.GetOverviewAsync(ct);
        return View(model);
    }

    // ── Products ──
    public async Task<IActionResult> Products(CancellationToken ct)
    {
        var products = await _productService.GetAllAsync(ct);
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = await _productService.GetForCreateAsync(ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await _productService.PopulateCategoriesAsync(model, ct);
            return View(model);
        }
        try
        {
            var imagePath = await _fileService.SaveImageAsync(model.ImageFile, ct);
            await _productService.CreateAsync(model, imagePath, ct);
            return RedirectToAction(nameof(Products));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            await _productService.PopulateCategoriesAsync(model, ct);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _productService.GetForEditAsync(id, ct);
        if (model is null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await _productService.PopulateCategoriesAsync(model, ct);
            return View(model);
        }
        try
        {
            var imagePath = await _fileService.SaveImageAsync(model.ImageFile, ct);
            var updated = await _productService.UpdateAsync(model, imagePath, ct);
            if (!updated) return NotFound();
            return RedirectToAction(nameof(Products));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            await _productService.PopulateCategoriesAsync(model, ct);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _productService.DeleteAsync(id, ct);
        return RedirectToAction(nameof(Products));
    }

    // ── Orders ──
    public async Task<IActionResult> Orders(CancellationToken ct)
    {
        var orders = await _orderService.GetAllAsync(ct);
        return View(orders);
    }

    public async Task<IActionResult> OrderDetails(int id, CancellationToken ct)
    {
        // No userId restriction — admin sees any order
        var order = await _orderService.GetDetailsAsync(id, null, ct);
        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status, CancellationToken ct)
    {
        await _orderService.UpdateStatusAsync(id, status, ct);
        return RedirectToAction(nameof(Orders));
    }
}