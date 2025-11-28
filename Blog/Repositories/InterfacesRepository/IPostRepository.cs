using Blog.API.Models;
using Blog.API.Models.DTO;
using Dapper;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface IPostRepository
    {
        Task<List<PostResponseDTO>> GetAllPostAsync();
        Task CreatePostAsync(Post post, int categoryId, int atuhorId);
        Task<bool> DeletePostAsync(int id);
        Task<bool> UpdatePost(int id, List<string> updates, DynamicParameters parameters);
        Task<PostResponseDTO> GetPostByIdAsync(int id);
        Task<List<Post>> GetAllPostTag();
        Task<Post> GetPostTag(int id);
    }
}
