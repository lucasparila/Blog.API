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
    public class PostController : ControllerBase, IPostController
    {
        private PostService postService;

        private ILogger<PostController> _logger;
        public PostController(PostService service, ILogger<PostController> logger)
        {
            this.postService = service;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");
        }

        [HttpGet("GetAllPost")]
        public async Task<ActionResult<List<PostResponseDTO>>> GetAllPostAsync()
        {
            try
            {
                var users = await postService.GetAllPostAsync();
                if (!users.IsNullOrEmpty())
                {
                    return Ok(users);
                }
                else
                {
                    return Ok("Não há postagens ainda");
                }

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao Buscar postagem");
                return StatusCode(500, "Erro interno.");
            }
        }

        [HttpPost("CreatePost")]
        public async Task<ActionResult> CreatePost(PostRequestDTO post)
        {
            try
            {
                await postService.CreatePost(post);

                return Ok("Post criada com sucesso!");

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao criar post");
                return StatusCode(500, "Erro interno.");
            }
        }

        [HttpDelete("DeletePost/{id}")]
        public async Task<ActionResult> DeletePost(int id)
        {
            try
            {
                bool retorno = await postService.DeletePost(id);
                if (retorno == true)
                {
                    return Ok("Post deletado com sucesso");
                }
                else
                {
                    return NotFound("post não encontrado");
                }

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao deletar post: {Id}", id);
                return StatusCode(500, "Erro interno do servidor.");
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdatePost(int id, UpdatePostDTO updatePost)
        {
            try
            {
                bool retorno = await postService.UpdatePost(id, updatePost);
                if (retorno == true)
                {
                    return Ok("Post atualizado com sucesso!");

                }
                else
                {
                    return NotFound("Post não encontrado");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao atualizar o post: {Id}", id);
                return StatusCode(500, "Erro interno.");
            }

        }
        [HttpGet("GetPostById/{id}")]
        public async Task<ActionResult<PostResponseDTO>> GetPostByIdAsync(int id)
        {
            try
            {
                var post = await postService.GetPostByIdAsync(id);
                if (post != null)
                {
                    return Ok(post);
                }
                else
                {
                    return NotFound("Post não encontrado");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Erro inesperado ao Buscar post: {Id}", id);
                return StatusCode(500, "Erro interno.");
            }
        }


        public async Task<ActionResult<PostTagResponseDTO>> GetPostTagAsync(int id)
        {
            return null;
        }
        public async Task<ActionResult<List<PostTagResponseDTO>>> GetAllPostTagAsync()
        {
            return null;
        }

        //[HttpGet("GetAllUserRoles")]

        //public async Task<ActionResult<List<UserRoleResponseDTO>>> GetAllUserRolesAsync()
        //{
        //    try
        //    {

        //        var userRoles = await userService.GetAllUserRoles();


        //        if (!userRoles.IsNullOrEmpty())
        //        {
        //            return Ok(userRoles);
        //        }
        //        else
        //        {
        //            return Ok("Não há papéis de usuários cadastrados");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogCritical(ex, "Erro inesperado ao Buscar papéis de usuários");
        //        return StatusCode(500, "Erro interno.");
        //    }

        //}



        //[HttpGet("GetUserRole/{id}")]

        //public async Task<ActionResult<UserRoleResponseDTO>> GetAllUserRoleAsync(int id)
        //{
        //    try
        //    {

        //        var userRoles = await userService.GetUserRole(id);


        //        if (userRoles != null)
        //        {
        //            return Ok(userRoles);
        //        }
        //        else
        //        {
        //            return Ok("Usuário não encontrado");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogCritical(ex, "Erro inesperado ao Buscar usuário");
        //        return StatusCode(500, "Erro interno.");
        //    }

        //}
    }
}
