using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Services.InterfacesService
{
    public interface IPostService
    {

        Task<List<PostResponseDTO>> GetAllPostAsync();
        Task CreatePost(PostRequestDTO user);
        Task<bool> DeletePost(int id);
        Task<bool> UpdatePost(int id, UpdatePostDTO updatePost);
        Task<PostResponseDTO> GetPostByIdAsync(int id);
        Task<PostTagResponseDTO> GetPostTagAsync(int id);
        Task<List<PostTagResponseDTO>> GetAllPostTagAsync();
    }
}
