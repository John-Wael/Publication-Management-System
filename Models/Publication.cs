using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BAPublications.Models
{
    
    public class Publication
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is req.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is req.")]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PublicationDate { get; set; } = DateTime.Today;

        [StringLength(50)]
        public string? ISBN { get; set; }

        [StringLength(120)]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public string? CoverImagePath { get; set; }

        public string? FilePath { get; set; }

        public string? FileName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
