using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers.InterfacesController
{
    public interface IUserController
    {
        ActionResult HeartBeat();
        Task<ActionResult<List<UserResponseDTO>>> GetAllUserAsync();
        Task<ActionResult> CreateUser(UserRequestDTO user);
        Task<ActionResult> DeleteUser(int id);
        Task<ActionResult> UpdateUser(int id, UpdateUserDTO updateUser);
        Task<ActionResult<UserRoleResponseDTO>> GetAllUserRoleAsync(int id);
    }
}
