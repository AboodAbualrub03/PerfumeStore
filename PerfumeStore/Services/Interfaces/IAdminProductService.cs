using PerfumeStore.ViewModels;

namespace PerfumeStore.Services.Interfaces;

public interface IAdminProductService
{
    Task<IEnumerable<ProductCardViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<ProductFormViewModel> GetForCreateAsync(CancellationToken ct = default);
    Task<ProductFormViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task CreateAsync(ProductFormViewModel model, string? savedImagePath, CancellationToken ct = default);
    Task<bool> UpdateAsync(ProductFormViewModel model, string? savedImagePath, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task PopulateCategoriesAsync(ProductFormViewModel model, CancellationToken ct = default);
}