using Microsoft.EntityFrameworkCore;
using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetByUserAsync(string userId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(ct);

    public async Task<Order?> GetWithDetailsAsync(int orderId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

    public async Task<IEnumerable<Order>> GetAllWithDetailsAsync(CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(ct);
}