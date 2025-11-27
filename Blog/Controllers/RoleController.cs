using Blog.API.Controllers.InterfacesController;
using Blog.API.Models.DTO;
using Blog.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase, IRoleController
    {

        private RoleService roleService;
        public RoleController(RoleService service)
        {
            this.roleService = service;
        }


        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");

        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<RoleResponseDTO>>> GetAllRoleAsync()
        {
            var categories = await roleService.GetAllRolesAsync();
            return Ok(categories);


        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateRole(RoleRequestDTO role)
        {
            await roleService.CreateRoleAsync(role);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteRole(int id)
        {
            await roleService.DeleteRoleAsync(id);
            return Ok();
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateRole(int id, RoleRequestDTO role)
        {
            await roleService.UpdateRoleAsync(id, role);
            return Ok();
        }
    }
}
