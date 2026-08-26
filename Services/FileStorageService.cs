using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace BAPublications.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string subFolder, string[] allowedExtensions, long maxFileSizeBytes)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    $"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");
            }

            if (file.Length > maxFileSizeBytes)
            {
                throw new InvalidOperationException(
                    $"File exceeds the maximum allowed size of {maxFileSizeBytes / (1024 * 1024)} MB.");
            }

            var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadsRoot);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadsRoot, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // This returned string (e.g. "/uploads/covers/xxx.jpg") is what gets stored on the
            // entity (Publication.CoverImagePath / FilePath). It's a web relative path, not a
            // disk path. app.UseStaticFiles() in Program.cs serves everything under wwwroot/
            // as the site root, so a leading "/uploads/..." path resolves directly to
            // wwwroot/uploads/... on disk. That's why Details.cshtml can just do
            // <img src="@Model.Publication.CoverImagePath" /> with no extra path building -
            // the browser requests /uploads/covers/xxx.jpg from the site, and static file
            // middleware serves it straight from wwwroot/uploads/covers/xxx.jpg.
            return $"/uploads/{subFolder}/{uniqueFileName}";
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var fullPath = ResolvePhysicalPath(relativePath);

            if (File.Exists(fullPath))
            {
                try { File.Delete(fullPath); } catch { /* best effort cleanup, ignore IO errors */ }
            }
        }

        public bool TryGetPhysicalPath(string? relativePath, out string physicalPath)
        {
            physicalPath = string.Empty;

            if (string.IsNullOrEmpty(relativePath)) return false;

            var fullPath = ResolvePhysicalPath(relativePath);
            if (!File.Exists(fullPath)) return false;

            physicalPath = fullPath;
            return true;
        }

        private string ResolvePhysicalPath(string relativePath) =>
            Path.Combine(
                _environment.WebRootPath,
                relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
    }
}
