using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Services.InterfacesService;

namespace Blog.API.Services
{
    public class UserService : IUserService
    {
        public UserRepository _userrepository { get; set; }

        public UserService(UserRepository userRepository)
        {
            _userrepository = userRepository;
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync()
        {
            return await _userrepository.GetAllUsersAsync();
        }
        public async Task CreateUserAsync(UserRequestDTO user)
        {
            var newUser = new User
            (
            user.Name,
            user.Email,
            user.PasswordHash,
            user.Bio,
            user.Image,
             user.Name.ToLower().Replace(" ", "-")
            );
            await _userrepository.CreateUserAsync(newUser);
        }

        public async Task DeleteUserAsync(int id)
        {
            await _userrepository.DeleteUserAsync(id);
        }

        public async Task UpdateUserPasswordAsync(string senha, int id)
        {
            
            await _userrepository.UpdateUserPasswordAsync(senha ,id);
        }

        public async Task UpdateUserBioAsync(string bio, int id)
        {

            await _userrepository.UpdateUserBioAsync(bio, id);
        }

        public async Task UpdateUserImageAsync(string image, int id)
        {

            await _userrepository.UpdateUserImageAsync(image, id);
        }
    }
}
