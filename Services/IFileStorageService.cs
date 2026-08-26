using Microsoft.AspNetCore.Http;

namespace BAPublications.Services
{
        public interface IFileStorageService
    {
        
        Task<string> SaveFileAsync(IFormFile file, string subFolder, string[] allowedExtensions, long maxFileSizeBytes);

        
        void DeleteFile(string? relativePath);

        bool TryGetPhysicalPath(string? relativePath, out string physicalPath);
    }
}
