using Blog.API.Models;
using Blog.API.Models.DTO;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface IUserRepository
    {
        Task<List<UserResponseDTO>> GetAllUsersAsync();
        Task CreateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task UpdateUserPasswordAsync(string senha, int id);
        Task UpdateUserImageAsync(string image, int id);
        Task UpdateUserBioAsync(string bio, int id);
    }
}
