using Blog.API.Models.DTO;

namespace Blog.API.Services.InterfacesService
{
    public interface IUserService
    {
        Task<List<UserResponseDTO>> GetAllUsersAsync();
        Task CreateUserAsync(UserRequestDTO user);
        Task DeleteUserAsync(int id);
        Task UpdateUserPasswordAsync(string senha, int id);
        Task UpdateUserBioAsync(string bio, int id);
        Task UpdateUserImageAsync(string image, int id);
    }
}
