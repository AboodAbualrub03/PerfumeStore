using PerfumeStore.Data.Repositories;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductListViewModel> GetProductListAsync(
        string? searchTerm = null,
        int? categoryId = null,
        string? gender = null,
        CancellationToken ct = default)
    {
        var products = await _unitOfWork.Products
            .GetProductsWithCategoryAsync(searchTerm, categoryId, gender, ct);

        var categories = await _unitOfWork.Categories.GetAllAsync(ct);

        // Map entities → ViewModels (controller/view never see entities)
        return new ProductListViewModel
        {
            SearchTerm = searchTerm,
            CategoryId = categoryId,
            Gender = gender,
            Products = products.Select(p => new ProductCardViewModel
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
            }),
            Categories = categories.Select(c => new CategoryFilterViewModel
            {
                Id = c.Id,
                Name = c.Name
            })
        };
    }
}