using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Interfaces;

public interface IProductService
{
    Task<ProductListViewModel> GetProductListAsync(
        string? searchTerm = null,
        int? categoryId = null,
        string? gender = null,
        CancellationToken ct = default);
}