using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers.InterfacesController
{
    public interface IPostController
    {
        ActionResult HeartBeat();
        Task<ActionResult<List<PostResponseDTO>>> GetAllPostAsync();
        Task<ActionResult> CreatePost(PostRequestDTO user);
        Task<ActionResult> DeletePost(int id);
        Task<ActionResult> UpdatePost(int id, UpdatePostDTO updatePost);
        Task<ActionResult<PostResponseDTO>> GetPostByIdAsync(int id);
        Task<ActionResult<PostTagResponseDTO>> GetPostTagAsync(int id);
        Task<ActionResult<List<PostTagResponseDTO>>> GetAllPostTagAsync();

    }
}
