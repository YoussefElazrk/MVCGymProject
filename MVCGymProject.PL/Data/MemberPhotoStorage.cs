namespace MVCGymProject.PL.Data;

/// <summary>
/// Stores the optional member photo under wwwroot/uploads/members and returns
/// the relative URL to save on the member. A member can also keep a plain
/// image URL instead, so this is only used when a file was actually picked.
/// </summary>
public static class MemberPhotoStorage
{
    public const long MaxBytes = 2 * 1024 * 1024;

    private const string Folder = "uploads/members";
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    public static async Task<(string? Url, string? Error)> SaveAsync(IFormFile? photo, IWebHostEnvironment environment)
    {
        if (photo is null || photo.Length == 0)
        {
            return (null, null);
        }

        if (photo.Length > MaxBytes)
        {
            return (null, "The photo must be 2 MB or smaller.");
        }

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return (null, "The photo must be a .jpg, .png, .webp or .gif image.");
        }

        var root = string.IsNullOrEmpty(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;

        var directory = Path.Combine(root, Folder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(directory, fileName);

        await using (var stream = File.Create(fullPath))
        {
            await photo.CopyToAsync(stream);
        }

        return ($"/{Folder}/{fileName}", null);
    }
}
