using Microsoft.AspNetCore.Http;
using PerfumeStore.Data.Repositories;
using PerfumeStore.Extensions;
using PerfumeStore.Models.Entities;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Services.Implementations;

public class CartService : ICartService
{
    private const string CartKey = "Cart";
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddAsync(ISession session, int productId, int quantity = 1, CancellationToken ct = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, ct);
        if (product is null || !product.IsActive) return;

        var cart = GetItems(session);
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);

        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                UnitPrice = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });
        }

        Save(session, cart);
    }

    public void Remove(ISession session, int productId)
    {
        var cart = GetItems(session);
        cart.RemoveAll(c => c.ProductId == productId);
        Save(session, cart);
    }

    public void UpdateQuantity(ISession session, int productId, int quantity)
    {
        var cart = GetItems(session);
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item is null) return;

        if (quantity <= 0)
            cart.RemoveAll(c => c.ProductId == productId);
        else
            item.Quantity = quantity;

        Save(session, cart);
    }

    public void Clear(ISession session) => session.Remove(CartKey);

    public List<CartItem> GetItems(ISession session)
        => session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

    public decimal GetTotal(ISession session)
        => GetItems(session).Sum(c => c.LineTotal);

    public int GetCount(ISession session)
        => GetItems(session).Sum(c => c.Quantity);

    private void Save(ISession session, List<CartItem> cart)
        => session.SetObject(CartKey, cart);
}