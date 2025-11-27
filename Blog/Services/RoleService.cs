using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Services.InterfacesService;

namespace Blog.API.Services
{
    public class RoleService : IRoleService
    {
        public RoleRepository _rolerepository { get; set; }

        public RoleService(RoleRepository roleRepository)
        {
            _rolerepository = roleRepository;
        }

        public async Task<List<RoleResponseDTO>> GetAllRolesAsync()
        {
            return await _rolerepository.GetAllRolesAsync();
        }
        public async Task CreateRoleAsync(RoleRequestDTO role)
        {
            var newrole= new Role
            (
             role.Name,
             role.Name.ToLower().Replace(" ", "-")
            );
            await _rolerepository.CreateRoleAsync(newrole);
        }

        public async Task DeleteRoleAsync(int id)
        {
            await _rolerepository.DeleteRoleAsync(id);
        }

        public async Task UpdateRoleAsync(int id, RoleRequestDTO role)
        {
            var updatedRole = new Role
            (
             role.Name,
             role.Name.ToLower().Replace(" ", "-")
            );
            await _rolerepository.UpdateRoleAsync(id, updatedRole);
        }
    }
}
