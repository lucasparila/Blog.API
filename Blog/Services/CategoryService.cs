using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Services.InterfacesService;

namespace Blog.API.Services
{
    public class CategoryService : ICategoryService
    {
        public CategoryRepository _categoryrepository { get; set; }

        public CategoryService(CategoryRepository categoryrepository)
        {
            _categoryrepository = categoryrepository;
        }

        public async Task<List<CategoryResponseDTO>> GetAllCategoriesAsync()
        {
            return await _categoryrepository.GetAllCategoriesAsync();
        }
        public async Task CreateCategoryAsync(CategoryRequestDTO category)
        {
            var newCategory = new Category
            (
             category.Name,
             category.Name.ToLower().Replace(" ", "-")
            );
            await _categoryrepository.CreateCategoryAsync(newCategory);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            await _categoryrepository.DeleteCategoryAsync(id);
        }

        public async Task UpdateCategoryAsync(int id, CategoryRequestDTO category)
        {
            var updatedCategory = new Category
            (
             category.Name,
             category.Name.ToLower().Replace(" ", "-")
            );
            await _categoryrepository.UpdateCategoryAsync(id, updatedCategory);
        }
    }
}
