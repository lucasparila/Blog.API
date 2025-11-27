using Blog.API.Models;
using Blog.API.Models.DTO;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface ICategoryRepository
    {
        Task<List<CategoryResponseDTO>> GetAllCategoriesAsync();
        Task CreateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
        Task UpdateCategoryAsync(int id, Category category);
    }
}
