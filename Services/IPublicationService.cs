using BAPublications.Models;
using Microsoft.AspNetCore.Http;

namespace BAPublications.Services
{
    public interface IPublicationService
    {
        Task<IEnumerable<Publication>> SearchAsync(string? searchTerm, int? categoryId);

        Task<Publication?> GetByIdAsync(int id);

        Task<Publication> CreateAsync(Publication publication, IFormFile? coverImage, IFormFile? attachment);

        Task<bool> UpdateAsync(
            Publication publication,
            IFormFile? coverImage,
            IFormFile? attachment,
            bool removeExistingCover,
            bool removeExistingFile);

        Task<bool> DeleteAsync(int id);
    }
}
