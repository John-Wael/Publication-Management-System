using BAPublications.Models;
using BAPublications.Repositories;

namespace BAPublications.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _categoryRepository;

        public CategoryService(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync() =>
            (await _categoryRepository.GetAllAsync()).OrderBy(c => c.Name);

        public async Task<Category?> GetCategoryByIdAsync(int id) =>
            await _categoryRepository.GetByIdAsync(id);
    }
}
