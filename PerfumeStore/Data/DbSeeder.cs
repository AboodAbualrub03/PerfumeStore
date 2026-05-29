using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerfumeStore.Models.Entities;

namespace PerfumeStore.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await context.Database.MigrateAsync();

        // ── Roles ──
        string[] roles = { "Admin", "Customer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // ── Admin user ──
        const string adminEmail = "admin@perfumestore.com";
        const string adminPassword = "Admin@123";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Store Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // ── Categories & Products (existing seed) ──
        if (await context.Categories.AnyAsync())
            return;

        var floral = new Category { Name = "Floral", Description = "Floral & romantic scents" };
        var woody = new Category { Name = "Woody", Description = "Warm woody fragrances" };
        var fresh = new Category { Name = "Fresh", Description = "Light & fresh everyday scents" };
        var oriental = new Category { Name = "Oriental", Description = "Rich oriental perfumes" };

        await context.Categories.AddRangeAsync(floral, woody, fresh, oriental);
        await context.SaveChangesAsync();

        var products = new List<Product>
        {
            new() { Name = "Rose Élégance", Brand = "Maison Lumière", Category = floral,
                    Description = "A timeless rose bouquet.", VolumeMl = 100, Gender = "Women",
                    Price = 89.99m, StockQuantity = 25 },
            new() { Name = "Velvet Oud", Brand = "Orient Noir", Category = oriental,
                    Description = "Deep oud with a velvet finish.", VolumeMl = 75, Gender = "Unisex",
                    Price = 145.00m, StockQuantity = 12 },
            new() { Name = "Cedar Storm", Brand = "Wildwood", Category = woody,
                    Description = "Bold cedar and vetiver.", VolumeMl = 100, Gender = "Men",
                    Price = 110.50m, StockQuantity = 18 },
            new() { Name = "Citrus Breeze", Brand = "Aqua Vie", Category = fresh,
                    Description = "Zesty citrus, perfect for summer.", VolumeMl = 50, Gender = "Unisex",
                    Price = 59.99m, StockQuantity = 40 },
            new() { Name = "Jasmine Nights", Brand = "Maison Lumière", Category = floral,
                    Description = "Intoxicating night-blooming jasmine.", VolumeMl = 100, Gender = "Women",
                    Price = 99.00m, StockQuantity = 22 },
            new() { Name = "Sandalwood Dusk", Brand = "Wildwood", Category = woody,
                    Description = "Creamy sandalwood warmth.", VolumeMl = 75, Gender = "Men",
                    Price = 125.00m, StockQuantity = 15 },
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}