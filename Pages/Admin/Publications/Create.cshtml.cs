using BAPublications.Models;
using BAPublications.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAPublications.Pages.Admin.Publications
{
    public class CreateModel : PageModel
    {
        private readonly IPublicationService _publicationService;
        private readonly ICategoryService _categoryService;

        public CreateModel(IPublicationService publicationService, ICategoryService categoryService)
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

        public SelectList CategoryOptions { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await LoadCategoriesAsync();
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
                await _publicationService.CreateAsync(Publication, CoverImage, Attachment);
            }
            catch (InvalidOperationException ex)
            {
                
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadCategoriesAsync();
                return Page();
            }

            TempData["SuccessMessage"] = "Publication created successfully.";
            return RedirectToPage("Index");
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            CategoryOptions = new SelectList(categories, "Id", "Name");
        }
    }
}
