namespace PerfumeStore.Models.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Perfume-specific fields
    public string? Brand { get; set; }
    public int VolumeMl { get; set; }            // 50ml, 100ml...
    public string? Gender { get; set; }          // Men / Women / Unisex

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key + Navigation
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}