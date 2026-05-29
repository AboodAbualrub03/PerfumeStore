using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Interfaces;

public interface IAdminDashboardService
{
    Task<AdminDashboardViewModel> GetOverviewAsync(CancellationToken ct = default);
}