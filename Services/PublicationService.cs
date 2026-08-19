using BAPublications.Models;
using BAPublications.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BAPublications.Services
{
    
    public class PublicationService : IPublicationService
    {
        private readonly IRepository<Publication> _publicationRepository;
        private readonly IWebHostEnvironment _environment;

        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly string[] AllowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".txt" };
        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

        public PublicationService(IRepository<Publication> publicationRepository, IWebHostEnvironment environment)
        {
            _publicationRepository = publicationRepository;
            _environment = environment;
        }

        public async Task<IEnumerable<Publication>> SearchAsync(string? searchTerm, int? categoryId)
        {
            IQueryable<Publication> query = _publicationRepository.Query().Include(p => p.Category);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(term) ||
                    p.Author.ToLower().Contains(term) ||
                    (p.Description != null && p.Description.ToLower().Contains(term)) ||
                    (p.Publisher != null && p.Publisher.ToLower().Contains(term)) ||
                    (p.ISBN != null && p.ISBN.ToLower().Contains(term)));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            return await query.OrderByDescending(p => p.PublicationDate).ToListAsync();
        }

        public async Task<Publication?> GetByIdAsync(int id)
        {
            return await _publicationRepository.Query()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Publication> CreateAsync(Publication publication, IFormFile? coverImage, IFormFile? attachment)
        {
            if (publication == null) throw new ArgumentNullException(nameof(publication));

            ValidatePublication(publication);

            if (coverImage != null && coverImage.Length > 0)
            {
                publication.CoverImagePath = await SaveFileAsync(coverImage, "covers", AllowedImageExtensions);
            }

            if (attachment != null && attachment.Length > 0)
            {
                publication.FilePath = await SaveFileAsync(attachment, "files", AllowedDocumentExtensions);
                publication.FileName = Path.GetFileName(attachment.FileName);
            }

            publication.CreatedAt = DateTime.UtcNow;
            publication.UpdatedAt = null;

            await _publicationRepository.AddAsync(publication);
            await _publicationRepository.SaveChangesAsync();

            return publication;
        }

        public async Task<bool> UpdateAsync(
            Publication publication,
            IFormFile? coverImage,
            IFormFile? attachment,
            bool removeExistingCover,
            bool removeExistingFile)
        {
            ValidatePublication(publication);

            var existing = await _publicationRepository.GetByIdAsync(publication.Id);
            if (existing == null) return false;

            existing.Title = publication.Title;
            existing.Author = publication.Author;
            existing.Description = publication.Description;
            existing.PublicationDate = publication.PublicationDate;
            existing.ISBN = publication.ISBN;
            existing.Publisher = publication.Publisher;
            existing.CategoryId = publication.CategoryId;
            existing.UpdatedAt = DateTime.UtcNow;

            if (removeExistingCover && !string.IsNullOrEmpty(existing.CoverImagePath))
            {
                DeletePhysicalFile(existing.CoverImagePath);
                existing.CoverImagePath = null;
            }

            if (coverImage != null && coverImage.Length > 0)
            {
                DeletePhysicalFile(existing.CoverImagePath);
                existing.CoverImagePath = await SaveFileAsync(coverImage, "covers", AllowedImageExtensions);
            }

            if (removeExistingFile && !string.IsNullOrEmpty(existing.FilePath))
            {
                DeletePhysicalFile(existing.FilePath);
                existing.FilePath = null;
                existing.FileName = null;
            }

            if (attachment != null && attachment.Length > 0)
            {
                DeletePhysicalFile(existing.FilePath);
                existing.FilePath = await SaveFileAsync(attachment, "files", AllowedDocumentExtensions);
                existing.FileName = Path.GetFileName(attachment.FileName);
            }

            _publicationRepository.Update(existing);
            await _publicationRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _publicationRepository.GetByIdAsync(id);
            if (existing == null) return false;

            DeletePhysicalFile(existing.CoverImagePath);
            DeletePhysicalFile(existing.FilePath);

            _publicationRepository.Remove(existing);
            await _publicationRepository.SaveChangesAsync();
            return true;
        }


        private static void ValidatePublication(Publication publication)
        {
            if (string.IsNullOrWhiteSpace(publication.Title))
                throw new InvalidOperationException("Title is required.");

            if (string.IsNullOrWhiteSpace(publication.Author))
                throw new InvalidOperationException("Author is required.");

            if (publication.CategoryId <= 0)
                throw new InvalidOperationException("A valid category must be selected.");

            if (publication.PublicationDate > DateTime.Today.AddDays(1))
                throw new InvalidOperationException("Publication date cannot be in the future.");
        }

        private async Task<string> SaveFileAsync(IFormFile file, string subFolder, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new InvalidOperationException(
                    $"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                throw new InvalidOperationException("File exceeds the maximum allowed size of 10 MB.");
            }

            var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadsRoot);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadsRoot, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{subFolder}/{uniqueFileName}";
        }

        private void DeletePhysicalFile(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;

            var fullPath = Path.Combine(
                _environment.WebRootPath,
                relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(fullPath))
            {
                try { File.Delete(fullPath); } catch { /* best effort cleanup, ignore IO errors */ }
            }
        }
    }
}
