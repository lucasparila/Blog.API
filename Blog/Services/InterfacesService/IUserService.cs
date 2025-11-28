using Blog.API.Models;
using Blog.API.Models.DTO;
using System.Threading.Tasks;

namespace Blog.API.Services.InterfacesService
{
    public interface IUserService
    {
        Task<List<UserResponseDTO>> GetAllUsersAsync();
        Task CreateUserAsync(UserRequestDTO user);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UpdateUser(int id, UpdateUserDTO updateUser);
        Task<List<UserRoleResponseDTO>> GetAllUserRoles();
        Task<UserRoleResponseDTO> GetUserRole(int id);
    }
}
