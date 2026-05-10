namespace Part2.GLMS.Monolith.Services;

public class MonolithFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    public MonolithFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(string FileName, string FullPath)> SaveAsync(IFormFile file)
    {
        var root = Path.Combine(_environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot"), "uploads", "contracts");
        Directory.CreateDirectory(root);
        var fileName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
        var fullPath = Path.Combine(root, fileName);
        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);
        return (fileName, fullPath);
    }
}
