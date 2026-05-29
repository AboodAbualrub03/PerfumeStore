using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IProductRepository Products { get; }
    public IRepository<Category> Categories { get; }
    public IOrderRepository Orders { get; }
    public IRepository<OrderItem> OrderItems { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Products = new ProductRepository(context);
        Categories = new Repository<Category>(context);
        Orders = new OrderRepository(context);
        OrderItems = new Repository<OrderItem>(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}