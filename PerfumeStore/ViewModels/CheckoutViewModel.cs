using System.ComponentModel.DataAnnotations;
using PerfumeStore.Models.Entities;

namespace PerfumeStore.ViewModels;

public class CheckoutViewModel
{
    [Required, StringLength(100), Display(Name = "FullName")]
    public string ShippingName { get; set; } = string.Empty;

    [Required, StringLength(300), Display(Name = "Address")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required, Phone, StringLength(30), Display(Name = "Phone")]
    public string ShippingPhone { get; set; } = string.Empty;

    // For display only — items come from session, not from the form
    public List<CartItem> Items { get; set; } = new();
    public decimal Total { get; set; }
}