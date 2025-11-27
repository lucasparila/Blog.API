using Blog.API.Models.DTO;

namespace Blog.API.Services.InterfacesService
{
    public interface IRoleService
    {
        Task<List<RoleResponseDTO>> GetAllRolesAsync();
        Task CreateRoleAsync(RoleRequestDTO role);
        Task DeleteRoleAsync(int id);
        Task UpdateRoleAsync(int id, RoleRequestDTO role);
    }
}
