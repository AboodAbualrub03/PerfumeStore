using PerfumeStore.Models.Entities;
using PerfumeStore.Models.Enums;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Interfaces;

public interface IOrderService
{
    // Returns the new order id
    Task<int> CreateOrderAsync(
        string userId, CheckoutViewModel checkout, List<CartItem> cartItems, CancellationToken ct = default);

    Task<IEnumerable<OrderListItemViewModel>> GetMyOrdersAsync(string userId, CancellationToken ct = default);

    Task<OrderDetailsViewModel?> GetDetailsAsync(int orderId, string? userIdRestrict = null, CancellationToken ct = default);

    Task<IEnumerable<OrderListItemViewModel>> GetAllAsync(CancellationToken ct = default);

    Task<bool> UpdateStatusAsync(int orderId, OrderStatus status, CancellationToken ct = default);
}