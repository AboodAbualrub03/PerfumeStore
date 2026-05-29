using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerfumeStore.Data;
using PerfumeStore.Models.Entities;
using PerfumeStore.Services.Interfaces;
using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Implementations;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminDashboardService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<AdminDashboardViewModel> GetOverviewAsync(CancellationToken ct = default)
    {
        // Run independent counts in parallel where possible
        var totalRevenue = await _context.Orders
            .Where(o => o.Status != Models.Enums.OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;

        var totalOrders = await _context.Orders.CountAsync(ct);
        var totalProducts = await _context.Products.CountAsync(ct);

        // Customers = users in "Customer" role
        var customerUsers = await _userManager.GetUsersInRoleAsync("Customer");

        var recent = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .Select(o => new RecentOrderViewModel
            {
                Id = o.Id,
                CustomerName = o.User.FullName ?? o.User.Email!,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status
            })
            .ToListAsync(ct);

        return new AdminDashboardViewModel
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = customerUsers.Count,
            RecentOrders = recent
        };
    }
}