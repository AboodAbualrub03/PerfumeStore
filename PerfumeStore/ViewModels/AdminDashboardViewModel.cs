namespace PerfumeStore.ViewModels;

public class AdminDashboardViewModel
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public IEnumerable<RecentOrderViewModel> RecentOrders { get; set; } = new List<RecentOrderViewModel>();
}

public class RecentOrderViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public Models.Enums.OrderStatus Status { get; set; }
}