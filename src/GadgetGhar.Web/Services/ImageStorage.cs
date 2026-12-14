namespace GadgetGhar.Web.Services;

public interface IImageStorage
{
    Task<(string? Path, string? Error)> SaveAsync(IFormFile file);
    void Delete(string? path);
}

/// <summary>Stores uploaded product images on disk. The folder is set by Storage:UploadPath.</summary>
public class ImageStorage : IImageStorage
{
    private const long MaxBytes = 2 * 1024 * 1024;
    private const string UrlPrefix = "/uploads/";
    public string Folder { get; }

    public ImageStorage(IConfiguration config, IWebHostEnvironment env)
    {
        var configured = config["Storage:UploadPath"];
        Folder = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "App_Data", "uploads")
            : Path.GetFullPath(configured);
        Directory.CreateDirectory(Folder);
    }

    public async Task<(string? Path, string? Error)> SaveAsync(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxBytes)
            return (null, "Image must be smaller than 2 MB.");

        using var memory = new MemoryStream();
        await file.CopyToAsync(memory);
        var bytes = memory.ToArray();

        // Check the file content, not the name the browser sent.
        var extension = DetectExtension(bytes);
        if (extension is null) return (null, "Only JPG, PNG or WEBP images are allowed.");

        var name = $"{Guid.NewGuid():N}{extension}";
        await File.WriteAllBytesAsync(System.IO.Path.Combine(Folder, name), bytes);
        return (UrlPrefix + name, null);
    }

    public void Delete(string? path)
    {
        if (path is null || !path.StartsWith(UrlPrefix)) return;   // seeded images stay
        var full = System.IO.Path.Combine(Folder, System.IO.Path.GetFileName(path));
        if (File.Exists(full)) File.Delete(full);
    }

    public static string? DetectExtension(byte[] b)
    {
        if (b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
            && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return ".webp";
        return null;
    }
}
