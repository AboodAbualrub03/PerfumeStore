using Microsoft.EntityFrameworkCore;
using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetProductsWithCategoryAsync(
        string? searchTerm = null,
        int? categoryId = null,
        string? gender = null,
        CancellationToken ct = default)
    {
        // Build query progressively — only applies filters that are provided
        var query = _dbSet
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();
            query = query.Where(p =>
                p.Name.Contains(searchTerm) ||
                (p.Brand != null && p.Brand.Contains(searchTerm)));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(gender))
            query = query.Where(p => p.Gender == gender);

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
    }

    public async Task<Product?> GetProductWithCategoryByIdAsync(int id, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    public async Task<IEnumerable<Product>> GetAllWithCategoryAsync(CancellationToken ct = default)
    => await _dbSet
        .AsNoTracking()
        .Include(p => p.Category)
        .OrderByDescending(p => p.CreatedAt)
        .ToListAsync(ct);
}