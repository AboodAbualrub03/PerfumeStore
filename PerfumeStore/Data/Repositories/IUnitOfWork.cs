using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IRepository<Category> Categories { get; }
    IOrderRepository Orders { get; }
    IRepository<OrderItem> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}