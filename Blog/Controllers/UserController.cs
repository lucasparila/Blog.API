using Blog.API.Controllers.InterfacesController;
using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Services;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase, IUserController
    {

        private UserService userService;
        public UserController(UserService service)
        {
            this.userService = service;
        }


        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");

        }

        [HttpGet("GetAllUser")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllUserAsync()
        {
            var users = await userService.GetAllUsersAsync();
            return Ok(users);


        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult> CreateUser(UserRequestDTO user)
        {
            await userService.CreateUserAsync(user);
            return Ok();
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            await userService.DeleteUserAsync(id);
            return Ok();
        }

        [HttpPut("UpdatePassword/{id}")]
        public async Task<ActionResult> UpdateUserPassword(int id, string senha)
        {
            await userService.UpdateUserPasswordAsync(senha, id);
            return Ok();
        }

        [HttpPut("UpdateBio/{id}")]
        public async Task<ActionResult> UpdateUserBio(int id, string bio)
        {
            await userService.UpdateUserBioAsync(bio, id);
            return Ok();
        }
        [HttpPut("UpdateImage/{id}")]
        public async Task<ActionResult> UpdateUserImage(int id, string image)
        {
            await userService.UpdateUserImageAsync(image, id);
            return Ok();
        }
    }
}
