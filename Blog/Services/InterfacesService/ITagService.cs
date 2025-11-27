using Blog.API.Models.DTO;

namespace Blog.API.Services.InterfacesService
{
    public interface ITagService
    {
        Task<List<TagResponseDTO>> GetAllTagsAsync();
        Task CreateTagAsync(TagRequestDTO tag);
        Task DeleteTagAsync(int id);
        Task UpdateTagAsync(int id, TagRequestDTO tag);
    }
}
