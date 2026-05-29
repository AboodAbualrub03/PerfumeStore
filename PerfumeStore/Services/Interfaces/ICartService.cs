using Microsoft.AspNetCore.Http;
using PerfumeStore.Models.Entities;

namespace PerfumeStore.Services.Interfaces;

public interface ICartService
{
    Task AddAsync(ISession session, int productId, int quantity = 1, CancellationToken ct = default);
    void Remove(ISession session, int productId);
    void UpdateQuantity(ISession session, int productId, int quantity);
    void Clear(ISession session);
    List<CartItem> GetItems(ISession session);
    decimal GetTotal(ISession session);
    int GetCount(ISession session);
}