using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public interface IProductRepository : IRepository<Product>
{
    // Include Category, with optional search & filtering
    Task<IEnumerable<Product>> GetProductsWithCategoryAsync(
        string? searchTerm = null,
        int? categoryId = null,
        string? gender = null,
        CancellationToken ct = default);

    Task<Product?> GetProductWithCategoryByIdAsync(int id, CancellationToken ct = default);
    // Admin: get ALL products including inactive, with category
    Task<IEnumerable<Product>> GetAllWithCategoryAsync(CancellationToken ct = default);
}