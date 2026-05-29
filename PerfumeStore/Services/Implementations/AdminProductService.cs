using Microsoft.AspNetCore.Mvc.Rendering;
using PerfumeStore.Data.Repositories;
using PerfumeStore.Models.Entities;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Implementations;

public class AdminProductService : IAdminProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductCardViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var products = await _unitOfWork.Products.GetAllWithCategoryAsync(ct);
        return products.Select(p => new ProductCardViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Brand = p.Brand,
            CategoryName = p.Category.Name,
            VolumeMl = p.VolumeMl,
            Gender = p.Gender,
            Price = p.Price,
            ImageUrl = p.ImageUrl,
            InStock = p.StockQuantity > 0
        });
    }

    public async Task<ProductFormViewModel> GetForCreateAsync(CancellationToken ct = default)
    {
        var model = new ProductFormViewModel();
        await PopulateCategoriesAsync(model, ct);
        return model;
    }

    public async Task<ProductFormViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var p = await _unitOfWork.Products.GetByIdAsync(id, ct);
        if (p is null) return null;

        var model = new ProductFormViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Brand = p.Brand,
            VolumeMl = p.VolumeMl,
            Gender = p.Gender,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            IsActive = p.IsActive,
            CategoryId = p.CategoryId,
            ImageUrl = p.ImageUrl
        };
        await PopulateCategoriesAsync(model, ct);
        return model;
    }

    public async Task CreateAsync(ProductFormViewModel model, string? savedImagePath, CancellationToken ct = default)
    {
        var product = new Product
        {
            Name = model.Name,
            Description = model.Description,
            Brand = model.Brand,
            VolumeMl = model.VolumeMl,
            Gender = model.Gender,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            IsActive = model.IsActive,
            CategoryId = model.CategoryId,
            ImageUrl = savedImagePath
        };
        await _unitOfWork.Products.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<bool> UpdateAsync(ProductFormViewModel model, string? savedImagePath, CancellationToken ct = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(model.Id, ct);
        if (product is null) return false;

        product.Name = model.Name;
        product.Description = model.Description;
        product.Brand = model.Brand;
        product.VolumeMl = model.VolumeMl;
        product.Gender = model.Gender;
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.IsActive = model.IsActive;
        product.CategoryId = model.CategoryId;

        // Only replace image if a new one was uploaded
        if (savedImagePath is not null)
            product.ImageUrl = savedImagePath;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, ct);
        if (product is null) return false;

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    public async Task PopulateCategoriesAsync(ProductFormViewModel model, CancellationToken ct = default)
    {
        var categories = await _unitOfWork.Categories.GetAllAsync(ct);
        model.Categories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });
    }
}