using Microsoft.EntityFrameworkCore;
using PerfumeStore.Data;
using PerfumeStore.Data.Repositories;
using PerfumeStore.Models.Entities;
using PerfumeStore.Models.Enums;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ApplicationDbContext _context;

    public OrderService(IUnitOfWork unitOfWork, ApplicationDbContext context)
    {
        _unitOfWork = unitOfWork;
        _context = context;
    }

    public async Task<int> CreateOrderAsync(
        string userId, CheckoutViewModel checkout, List<CartItem> cartItems, CancellationToken ct = default)
    {
        if (cartItems is null || cartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        // Use a DB transaction — order + stock decrement must succeed together
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var order = new Order
            {
                UserId = userId,
                ShippingName = checkout.ShippingName,
                ShippingAddress = checkout.ShippingAddress,
                ShippingPhone = checkout.ShippingPhone,
                Status = OrderStatus.Pending,
                OrderDate = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };

            decimal total = 0m;

            foreach (var item in cartItems)
            {
                // Re-fetch product to validate price & stock against the DB, not the cart
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, ct);
                if (product is null || !product.IsActive)
                    throw new InvalidOperationException($"Product {item.Name} is no longer available.");

                if (product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for {product.Name}.");

                // Decrement stock
                product.StockQuantity -= item.Quantity;
                _unitOfWork.Products.Update(product);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price // server-side price, never trust the cart
                });

                total += product.Price * item.Quantity;
            }

            order.TotalAmount = total;

            await _unitOfWork.Orders.AddAsync(order, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);
            return order.Id;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<IEnumerable<OrderListItemViewModel>> GetMyOrdersAsync(string userId, CancellationToken ct = default)
    {
        var orders = await _unitOfWork.Orders.GetByUserAsync(userId, ct);
        return orders.Select(o => new OrderListItemViewModel
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            ItemCount = o.OrderItems.Sum(i => i.Quantity)
        });
    }

    public async Task<OrderDetailsViewModel?> GetDetailsAsync(int orderId, string? userIdRestrict = null, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId, ct);
        if (order is null) return null;

        // Authorization check: customer can only see their own orders
        if (userIdRestrict is not null && order.UserId != userIdRestrict)
            return null;

        return new OrderDetailsViewModel
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            ShippingName = order.ShippingName,
            ShippingAddress = order.ShippingAddress,
            ShippingPhone = order.ShippingPhone,
            Items = order.OrderItems.Select(oi => new OrderLineViewModel
            {
                ProductName = oi.Product.Name,
                Brand = oi.Product.Brand,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
    }

    public async Task<IEnumerable<OrderListItemViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var orders = await _unitOfWork.Orders.GetAllWithDetailsAsync(ct);
        return orders.Select(o => new OrderListItemViewModel
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            ItemCount = o.OrderItems.Sum(i => i.Quantity)
        });
    }

    public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus status, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId, ct);
        if (order is null) return false;

        order.Status = status;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }
}