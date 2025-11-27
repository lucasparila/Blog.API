using Blog.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers.InterfacesController
{
    public interface ITagController
    {
        ActionResult HeartBeat();
        Task<ActionResult<List<TagResponseDTO>>> GetAllTagAsync();
        Task<ActionResult> CreateTag(TagRequestDTO tag);
        Task<ActionResult> DeleteTag(int id);
        Task<ActionResult> UpdateTag(int id, TagRequestDTO tag);
    }
}
