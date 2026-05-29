using PerfumeStore.Models.Enums;

namespace PerfumeStore.ViewModels;

public class OrderDetailsViewModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string ShippingName { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public List<OrderLineViewModel> Items { get; set; } = new();
}

public class OrderLineViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}