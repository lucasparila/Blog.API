using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Repositories.InterfacesRepository;
using Blog.API.Services.InterfacesService;
using Dapper;
using System.Threading.Tasks;

namespace Blog.API.Services
{
    public class PostService : IPostService
    {
        public PostRepository _postrepository { get; set; }
        private readonly ILogger<PostService> _logger;
        public PostService(PostRepository postRepository, ILogger<PostService> logger)
        {
            _postrepository = postRepository;
            _logger = logger;
        }

        public async Task<List<PostResponseDTO>> GetAllPostAsync()
        {
            try
            {
                return await _postrepository.GetAllPostAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao buscar postagens: " + ex.Message);
                throw;
            }

        }
        public async Task CreatePost(PostRequestDTO post)
        {
            try
            {
                var newPost = new Post
                (
                    post.AuthorId,
                    post.CategoryId,
                    post.Title,
                    post.Summary,
                    post.Body,
                    post.Title.ToLower().Replace(" ", "-")
                 );
                await _postrepository.CreatePostAsync(newPost, post.CategoryId, post.AuthorId);


            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao criar usuário: " + ex.Message);
                throw;
            }

        }

        public async Task<bool> DeletePost(int id)
        {
            try
            {
                return await _postrepository.DeletePostAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao deletar usuário: " + ex.Message);
                throw;
            }

        }

        public async Task<bool> UpdatePost(int id, UpdatePostDTO updatePost)
        {
            try
            {


                var updates = new List<string>();
                var parameters = new DynamicParameters();
                parameters.Add("Id", id);

                if (updatePost.CategoryId > 0)
                {
                    updates.Add("CategoryId = @CategoryId");
                    parameters.Add("CategoryId", updatePost.CategoryId);
                }
                if (updatePost.AuthorId > 0)
                {
                    updates.Add("AuthorId = @AuthorId");
                    parameters.Add("AuthorId", updatePost.AuthorId);
                }

                if (!string.IsNullOrEmpty(updatePost.Title))
                {
                    updates.Add("Title = @Title");
                    parameters.Add("Title", updatePost.Title);
                    updates.Add("Slug = @Slug");
                    parameters.Add("Slug", updatePost.Title.ToLower().Replace(" ", "-"));
                }

                if (!string.IsNullOrEmpty(updatePost.Summary))
                {
                    updates.Add("Summary = @Summary");
                    parameters.Add("Summary", updatePost.Summary);
                }
                if (!string.IsNullOrEmpty(updatePost.Body))
                {
                    updates.Add("Body = @Body");
                    parameters.Add("Body", updatePost.Body);
                }




                return await _postrepository.UpdatePost(id, updates, parameters);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao atualizar usuário com Id {Id}", id);
                throw;
            }
        }


        public async Task<PostResponseDTO> GetPostByIdAsync(int id)
        {
             try
            {
                return await _postrepository.GetPostByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro inesperado ao buscar postagem por Id: " + ex.Message);
                throw;
            }

        }
        public async Task<PostTagResponseDTO> GetPostTagAsync(int id)
        {
            return null;
        }
        public async Task<List<PostTagResponseDTO>> GetAllPostTagAsync()
        {
            return null;
        }



        //public async Task<List<UserRoleResponseDTO>> GetAllUserRoles()
        //{
        //    try
        //    {
        //        List<UserRoleResponseDTO> userRole = new List<UserRoleResponseDTO>();
        //        var userRoles = await _userrepository.GetAllUserRoles();

        //        foreach (var u in userRoles)
        //        {
        //            string rol = "";
        //            var userrole = new UserRoleResponseDTO(u.Name, u.Email, u.Image, u.Bio);

        //            foreach (var r in u.roles)
        //            {
        //                rol += r.Name + "; ";
        //            }

        //            userrole.RoleName = rol;
        //            userRole.Add(userrole);
        //        }

        //        return userRole;

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Erro inesperado ao buscar usuários e suas funções: " + ex.Message);
        //        throw;

        //    }
        //}

        //public async Task<UserRoleResponseDTO> GetUserRole(int id)
        //{
        //    try
        //    {
        //        User userRole = await _userrepository.GetUserRole(id);
        //        if(userRole == null)
        //        {
        //            return null;
        //        }
        //        string rol = "";
        //        var userrole = new UserRoleResponseDTO(userRole.Name, userRole.Email, userRole.Image, userRole.Bio);

        //        foreach (var r in userRole.roles)
        //        {
        //            rol += r.Name + "; ";
        //        }
        //        userrole.RoleName = rol;

        //        return userrole;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Erro inesperado ao buscar usuário e suas funções: " + ex.Message);
        //        throw;

        //    }

        //}
    }
}
