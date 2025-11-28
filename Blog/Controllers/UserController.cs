using Blog.API.Controllers.InterfacesController;
using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Services;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase, IUserController
    {
        private UserService userService;

        private ILogger<UserController> _logger;
        public UserController(UserService service, ILogger<UserController> logger)
        {
            this.userService = service;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");
        }

        [HttpGet("GetAllUser")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetAllUserAsync()
        {
            try
            {
                var users = await userService.GetAllUsersAsync();
                if (!users.IsNullOrEmpty())
                {
                    return Ok(users);
                }
                else
                {
                    return Ok("Não há usuários cadastrados");
                }

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao Buscar usuários");
                return StatusCode(500, "Erro interno.");
            }
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult> CreateUser(UserRequestDTO user)
        {
            try
            {
                await userService.CreateUserAsync(user);

                return Ok("Usuário criado com sucesso!");

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao criar usuário");
                return StatusCode(500, "Erro interno.");
            }
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                bool retorno = await userService.DeleteUserAsync(id);
                if (retorno == true)
                {
                    return Ok("Usuário deletado com sucesso");
                }
                else
                {
                    return NotFound("Usuário não encontrado");
                }

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao deletar usuário: {Id}", id);
                return StatusCode(500, "Erro interno do servidor.");
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateUser(int id, UpdateUserDTO updateUser)
        {
            try
            {
                bool retorno = await userService.UpdateUser(id, updateUser);
                if (retorno == true)
                {
                    return Ok("Usuário atualizado com sucesso!");

                }
                else
                {
                    return NotFound("Usuário não encontrado");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao atualizar o usuário: {Id}", id);
                return StatusCode(500, "Erro interno.");
            }

        }

        [HttpGet("GetAllUserRoles")]

        public async Task<ActionResult<List<UserRoleResponseDTO>>> GetAllUserRolesAsync()
        {
            try
            {
                
                var userRoles = await userService.GetAllUserRoles();
                
                
                if (!userRoles.IsNullOrEmpty())
                {
                    return Ok(userRoles);
                }
                else
                {
                    return Ok("Não há papéis de usuários cadastrados");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao Buscar papéis de usuários");
                return StatusCode(500, "Erro interno.");
            }

        }



        [HttpGet("GetUserRole/{id}")]

        public async Task<ActionResult<UserRoleResponseDTO>> GetAllUserRoleAsync(int id)
        {
            try
            {

                var userRoles = await userService.GetUserRole(id);


                if (userRoles != null)
                {
                    return Ok(userRoles);
                }
                else
                {
                    return Ok("Usuário não encontrado");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao Buscar usuário");
                return StatusCode(500, "Erro interno.");
            }

        }
    }
}
