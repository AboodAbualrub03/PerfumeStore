using PerfumeStore.Models.Enums;

namespace PerfumeStore.ViewModels;

public class OrderListItemViewModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public int ItemCount { get; set; }
}