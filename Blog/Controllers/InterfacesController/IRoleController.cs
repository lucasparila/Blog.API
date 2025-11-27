using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers.InterfacesController
{
    public interface IRoleController
    {
        ActionResult HeartBeat();
        Task<ActionResult<List<RoleResponseDTO>>> GetAllRoleAsync();
        Task<ActionResult> CreateRole(RoleRequestDTO role);
        Task<ActionResult> DeleteRole(int id);
        Task<ActionResult> UpdateRole(int id, RoleRequestDTO role);
    }
}
