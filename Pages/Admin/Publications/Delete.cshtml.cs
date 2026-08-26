using BAPublications.Models;
using BAPublications.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAPublications.Pages.Admin.Publications
{
    public class DeleteModel : PageModel
    {
        private readonly IPublicationService _publicationService;

        public DeleteModel(IPublicationService publicationService)
        {
            _publicationService = publicationService;
        }

        [BindProperty]
        public Publication Publication { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var publication = await _publicationService.GetByIdAsync(id);
            if (publication == null)
            {
                return NotFound();
            }

            Publication = publication;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            await _publicationService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Publication deleted successfully.";
            return RedirectToPage("Index");
        }
    }
}
