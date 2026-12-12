namespace EcommerceMvc.PL.Utilities;

public interface IImageStorage
{
    /// <summary>Saves the file under a random name and returns its web path, or null if it is not a real image.</summary>
    Task<string?> SaveAsync(IFormFile file);

    void Delete(string? webPath);
}

public class ImageStorage(IWebHostEnvironment env) : IImageStorage
{
    private const string Folder = "uploads/products";

    public async Task<string?> SaveAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        // The extension can be faked, so also check the first bytes of the file.
        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var read = await stream.ReadAsync(header);
        if (!LooksLikeImage(header.AsSpan(0, read))) return null;
        stream.Position = 0;

        var directory = Path.Combine(env.WebRootPath, Folder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(directory);

        // Never trust the client's file name: use our own.
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var target = File.Create(Path.Combine(directory, fileName));
        await stream.CopyToAsync(target);

        return $"/{Folder}/{fileName}";
    }

    public void Delete(string? webPath)
    {
        if (string.IsNullOrEmpty(webPath) || !webPath.StartsWith($"/{Folder}/")) return;

        var path = Path.Combine(env.WebRootPath, webPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(path)) File.Delete(path);
    }

    private static bool LooksLikeImage(ReadOnlySpan<byte> h)
    {
        if (h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return true;                 // JPEG
        if (h.Length >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return true; // PNG
        return h.Length >= 12 && h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46          // RIFF....WEBP
               && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50;
    }
}
