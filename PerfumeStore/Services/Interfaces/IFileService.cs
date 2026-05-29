using Microsoft.AspNetCore.Http;

namespace PerfumeStore.Services.Interfaces;

public interface IFileService
{
    // Returns the relative web path (e.g. /images/products/abc.jpg) or null
    Task<string?> SaveImageAsync(IFormFile? file, CancellationToken ct = default);
}