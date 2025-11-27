using Blog.API.Models;
using Blog.API.Models.DTO;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface IRoleRepository
    {
        Task<List<RoleResponseDTO>> GetAllRolesAsync();
        Task CreateRoleAsync(Role role);
        Task DeleteRoleAsync(int id);
        Task UpdateRoleAsync(int id, Role role);
    }
}
