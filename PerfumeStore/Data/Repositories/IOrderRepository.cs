using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetByUserAsync(string userId, CancellationToken ct = default);
    Task<Order?> GetWithDetailsAsync(int orderId, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetAllWithDetailsAsync(CancellationToken ct = default);
}