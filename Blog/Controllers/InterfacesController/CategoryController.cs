using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Services;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Blog.API.Controllers.InterfacesController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase, ICategoryController
    {

        private CategoryService categoryService;
        public CategoryController(CategoryService service)
        {
            this.categoryService = service;
        }


        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");

        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<CategoryResponseDTO>>> GetAllCategoryAsync()
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            return Ok(categories);


        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateCategory(CategoryRequestDTO category)
        {
            await categoryService.CreateCategoryAsync(category);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            await categoryService.DeleteCategoryAsync(id);
            return Ok();
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateCategory(int id, CategoryRequestDTO category)
        {
            await categoryService.UpdateCategoryAsync(id, category);
            return Ok();
        }
    }
}
