using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Repositories.InterfacesRepository;
using Blog.API.Services.InterfacesService;
using Dapper;

namespace Blog.API.Services
{
    public class UserService : IUserService
    {
        public UserRepository _userrepository { get; set; }
        private readonly ILogger<UserService> _logger;
        public UserService(UserRepository userRepository, ILogger<UserService> logger)
        {
            _userrepository = userRepository;
            _logger = logger;
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync()
        {
            try
            {
                return await _userrepository.GetAllUsersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao buscar usuários: " + ex.Message);
                throw;
            }

        }
        public async Task CreateUserAsync(UserRequestDTO user)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao criar usuário: " + ex.Message);
                throw;
            }

        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                return await _userrepository.DeleteUserAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao deletar usuário: " + ex.Message);
                throw;
            }

        }

        public async Task<bool> UpdateUser(int id, UpdateUserDTO updateUser)
        {
            try
            {


                var updates = new List<string>();
                var parameters = new DynamicParameters();
                parameters.Add("Id", id);

                if (!string.IsNullOrEmpty(updateUser.Name))
                {
                    updates.Add("Name = @Name");
                    parameters.Add("Name", updateUser.Name);
                    updates.Add("Slug = @Slug");
                    parameters.Add("Slug", updateUser.Name.ToLower().Replace(" ", "-"));
                }

                if (!string.IsNullOrEmpty(updateUser.Email))
                {
                    updates.Add("Email = @Email");
                    parameters.Add("Email", updateUser.Email);
                }

                if (!string.IsNullOrEmpty(updateUser.Bio))
                {
                    updates.Add("Bio = @Bio");
                    parameters.Add("Bio", updateUser.Bio);
                }

                if (!string.IsNullOrEmpty(updateUser.Image))
                {
                    updates.Add("Image = @Image");
                    parameters.Add("Image", updateUser.Image);
                }

                if (!string.IsNullOrEmpty(updateUser.PasswordHash))
                {
                    updates.Add("PasswordHash = @PasswordHash");
                    parameters.Add("PasswordHash", updateUser.PasswordHash);
                }

                return await _userrepository.UpdateUser(id, updates, parameters);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao atualizar usuário com Id {Id}", id);
                throw;
            }
        }

        public async Task<List<UserRoleResponseDTO>> GetAllUserRoles()
        {
            try
            {
                List<UserRoleResponseDTO> userRole = new List<UserRoleResponseDTO>();
                var userRoles = await _userrepository.GetAllUserRoles();

                foreach (var u in userRoles)
                {
                    string rol = "";
                    var userrole = new UserRoleResponseDTO(u.Name, u.Email, u.Image, u.Bio);

                    foreach (var r in u.roles)
                    {
                        rol += r.Name + "; ";
                    }

                    userrole.RoleName = rol;
                    userRole.Add(userrole);
                }

                return userRole;

            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao buscar usuários e suas funções: " + ex.Message);
                throw;

            }
        }

        public async Task<UserRoleResponseDTO> GetUserRole(int id)
        {
            try
            {
                User userRole = await _userrepository.GetUserRole(id);
                if(userRole == null)
                {
                    return null;
                }
                string rol = "";
                var userrole = new UserRoleResponseDTO(userRole.Name, userRole.Email, userRole.Image, userRole.Bio);

                foreach (var r in userRole.roles)
                {
                    rol += r.Name + "; ";
                }
                userrole.RoleName = rol;

                return userrole;
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao buscar usuário e suas funções: " + ex.Message);
                throw;

            }

        }
    }
}
