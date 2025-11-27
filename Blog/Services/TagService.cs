using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories;
using Blog.API.Services.InterfacesService;

namespace Blog.API.Services
{
    public class TagService : ITagService
    {
        public TagRepository _tagrepository { get; set; }

        public TagService(TagRepository tagRepository)
        {
            _tagrepository = tagRepository;
        }

        public async Task<List<TagResponseDTO>> GetAllTagsAsync()
        {
            return await _tagrepository.GetAllTagsAsync();
        }
        public async Task CreateTagAsync(TagRequestDTO tag)
        {
            var newtag= new Tag
            (
             tag.Name,
             tag.Name.ToLower().Replace(" ", "-")
            );
            await _tagrepository.CreateTagAsync(newtag);
        }

        public async Task DeleteTagAsync(int id)
        {
            await _tagrepository.DeleteTagAsync(id);
        }

        public async Task UpdateTagAsync(int id, TagRequestDTO tag)
        {
            var updatedTag = new Tag
            (
             tag.Name,
             tag.Name.ToLower().Replace(" ", "-")
            );
            await _tagrepository.UpdateTagAsync(id, updatedTag);
        }
    }
}
