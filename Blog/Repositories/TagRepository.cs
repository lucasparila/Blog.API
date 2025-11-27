using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly SqlConnection _connection;

        public TagRepository(ConnectionDB connectionDB)
        {
            _connection = connectionDB.GetConnection();
        }

        public async Task<List<TagResponseDTO>> GetAllTagsAsync() 
        {
            var sql = "SELECT Name, Slug FROM Tag";
            
            var roles = (await _connection.QueryAsync<TagResponseDTO>(sql)).ToList();
            
            return roles;
        }

        public async Task CreateTagAsync(Tag tag)
        {
            var sql = "INSERT INTO Tag (Name, Slug) VALUES (@Name, @Slug)";
            var parameters = new { tag.Name, tag.Slug }; 
            await _connection.ExecuteAsync(sql, parameters);

        }

        public async Task DeleteTagAsync(int id)
        {
            var sql = "DELETE FROM Tag WHERE Id = @Id";
            var parameters = new { Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateTagAsync(int id, Tag tag)
        {
            var sql = "UPDATE Tag SET Name = @Name, Slug = @Slug WHERE Id = @Id";
            var parameters = new { Name = tag.Name, Slug = tag.Slug, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }
    }
}

