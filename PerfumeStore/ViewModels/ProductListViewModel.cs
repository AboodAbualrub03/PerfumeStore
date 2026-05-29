namespace PerfumeStore.ViewModels;

// Holds products + the current filter state (so the form remembers selections)
public class ProductListViewModel
{
    public IEnumerable<ProductCardViewModel> Products { get; set; } = new List<ProductCardViewModel>();
    public IEnumerable<CategoryFilterViewModel> Categories { get; set; } = new List<CategoryFilterViewModel>();

    // Current filters
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public string? Gender { get; set; }
}

public class CategoryFilterViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}