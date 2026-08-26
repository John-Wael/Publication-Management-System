using BAPublications.Models;
using BAPublications.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAPublications.Pages.Admin.Publications
{
    public class EditModel : PageModel
    {
        private readonly IPublicationService _publicationService;
        private readonly ICategoryService _categoryService;

        public EditModel(IPublicationService publicationService, ICategoryService categoryService)
        {
            _publicationService = publicationService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Publication Publication { get; set; } = new();

        [BindProperty]
        public IFormFile? CoverImage { get; set; }

        [BindProperty]
        public IFormFile? Attachment { get; set; }

        [BindProperty]
        public bool RemoveExistingCover { get; set; }

        [BindProperty]
        public bool RemoveExistingFile { get; set; }

        public SelectList CategoryOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await _publicationService.GetByIdAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;
            await LoadCategoriesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Publication.Category");

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            try
            {
                var success = await _publicationService.UpdateAsync(
                    Publication, CoverImage, Attachment, RemoveExistingCover, RemoveExistingFile);

                if (!success)
                {
                    return NotFound();
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadCategoriesAsync();
                return Page();
            }

            TempData["SuccessMessage"] = "Publication updated successfully.";
            return RedirectToPage("Index");
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            CategoryOptions = new SelectList(categories, "Id", "Name", Publication.CategoryId);
        }
    }
}
