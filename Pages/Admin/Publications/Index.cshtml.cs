using BAPublications.Models;
using BAPublications.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAPublications.Pages.Admin.Publications
{
    public class IndexModel : PageModel
    {
        private readonly IPublicationService _publicationService;
        private readonly ICategoryService _categoryService;

        public IndexModel(IPublicationService publicationService, ICategoryService categoryService)
        {
            _publicationService = publicationService;
            _categoryService = categoryService;
        }

        public IList<Publication> Publications { get; set; } = new List<Publication>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();

        [Microsoft.AspNetCore.Mvc.BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [Microsoft.AspNetCore.Mvc.BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _categoryService.GetAllCategoriesAsync();
            Publications = (await _publicationService.SearchAsync(SearchTerm, CategoryId)).ToList();
        }
    }
}
