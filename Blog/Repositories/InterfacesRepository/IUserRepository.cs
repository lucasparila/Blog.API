using Blog.API.Models;
using Blog.API.Models.DTO;
using Dapper;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface IUserRepository
    {
        Task<List<UserResponseDTO>> GetAllUsersAsync();
        Task CreateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UpdateUser(int id, List<string> updates, DynamicParameters parameters);
        Task<List<User>> GetAllUserRoles();
        Task<User> GetUserRole(int id);
    }
}
