using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using PerfumeStore.Services.Interfaces;

namespace PerfumeStore.Services.Implementations;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxBytes = 3 * 1024 * 1024; // 3 MB

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string?> SaveImageAsync(IFormFile? file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            return null;

        if (file.Length > MaxBytes)
            throw new InvalidOperationException("File exceeds 3 MB limit.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException("Unsupported file type.");

        var uploadsDir = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(uploadsDir);

        // Random file name — never trust the user's file name
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        // Web-accessible relative path
        return $"/images/products/{fileName}";
    }
}