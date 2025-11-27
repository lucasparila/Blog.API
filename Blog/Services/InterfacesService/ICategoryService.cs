using Blog.API.Models.DTO;

namespace Blog.API.Services.InterfacesService
{
    public interface ICategoryService
    {
        Task<List<CategoryResponseDTO>> GetAllCategoriesAsync();
        Task CreateCategoryAsync(CategoryRequestDTO category);
        Task DeleteCategoryAsync(int id);
        Task UpdateCategoryAsync(int id, CategoryRequestDTO category);
    }
}
