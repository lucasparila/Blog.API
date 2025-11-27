using Blog.API.Models;
using Blog.API.Models.DTO;

namespace Blog.API.Repositories.InterfacesRepository
{
    public interface ITagRepository
    {
        Task<List<TagResponseDTO>> GetAllTagsAsync();
        Task CreateTagAsync(Tag tag);
        Task DeleteTagAsync(int id);
        Task UpdateTagAsync(int id, Tag tag);
    }
}
