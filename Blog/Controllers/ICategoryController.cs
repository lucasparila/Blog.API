using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    public interface ICategoryController
    {
        ActionResult HeartBeat();
        Task<ActionResult<List<CategoryResponseDTO>>> GetAllCategoryAsync();
        Task<ActionResult> CreateCategory(CategoryRequestDTO category);
        Task<ActionResult> DeleteCategory(int id);
        Task<ActionResult> UpdateCategory(int id, CategoryRequestDTO category);
    }
}
