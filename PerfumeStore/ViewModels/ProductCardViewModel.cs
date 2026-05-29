namespace PerfumeStore.ViewModels;

// What the product card needs — no entities leak to the view
public class ProductCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int VolumeMl { get; set; }
    public string? Gender { get; set; }
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool InStock { get; set; }
}