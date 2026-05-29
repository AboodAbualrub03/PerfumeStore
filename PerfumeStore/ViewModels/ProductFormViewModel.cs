using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PerfumeStore.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100), Display(Name = "ProductName")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500), Display(Name = "Description")]
    public string? Description { get; set; }

    [StringLength(80), Display(Name = "Brand")]
    public string? Brand { get; set; }

    [Range(1, 1000), Display(Name = "VolumeMl")]
    public int VolumeMl { get; set; }

    [Display(Name = "Gender")]
    public string? Gender { get; set; }

    [Range(0.01, 100000), Display(Name = "Price")]
    public decimal Price { get; set; }

    [Range(0, 100000), Display(Name = "Stock")]
    public int StockQuantity { get; set; }

    [Display(Name = "IsActive")]
    public bool IsActive { get; set; } = true;

    [Required, Display(Name = "Category")]
    public int CategoryId { get; set; }

    // Existing image path (when editing)
    public string? ImageUrl { get; set; }

    // New uploaded image (optional)
    [Display(Name = "Image")]
    public IFormFile? ImageFile { get; set; }

    // Dropdown source — populated by the controller
    public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}