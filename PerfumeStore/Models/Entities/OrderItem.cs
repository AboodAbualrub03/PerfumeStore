namespace PerfumeStore.Models.Entities;

public class OrderItem
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    // Snapshot the price at purchase time — product price may change later
    public decimal UnitPrice { get; set; }

    // FKs
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}