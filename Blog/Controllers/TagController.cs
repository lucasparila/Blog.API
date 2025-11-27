using Blog.API.Controllers.InterfacesController;
using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Services;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Blog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase, ITagController
    {

        private TagService tagService;
        public TagController(TagService service)
        {
            this.tagService = service;
        }


        [HttpGet]
        public ActionResult HeartBeat()
        {
            return Ok("Online");

        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<TagResponseDTO>>> GetAllTagAsync()
        {
            var tags = await tagService.GetAllTagsAsync();
            return Ok(tags);


        }

        [HttpPost("Create")]
        public async Task<ActionResult> CreateTag(TagRequestDTO tag)
        {
            await tagService.CreateTagAsync(tag);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteTag(int id)
        {
            await tagService.DeleteTagAsync(id);
            return Ok();
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult> UpdateTag(int id, TagRequestDTO tag)
        {
            await tagService.UpdateTagAsync(id, tag);
            return Ok();
        }
    }
}
