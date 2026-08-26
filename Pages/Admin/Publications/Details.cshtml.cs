using BAPublications.Models;
using BAPublications.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAPublications.Pages.Admin.Publications
{
    public class DetailsModel : PageModel
    {
        private readonly IPublicationService _publicationService;

        public DetailsModel(IPublicationService publicationService)
        {
            _publicationService = publicationService;
        }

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
    }
}
