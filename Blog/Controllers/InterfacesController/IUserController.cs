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
        Task<ActionResult> UpdateUserPassword(int id, string senha);
        Task<ActionResult> UpdateUserBio(int id, string bio);
        Task<ActionResult> UpdateUserImage(int id, string image);
    }
}
