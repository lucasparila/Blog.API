using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly SqlConnection _connection;

        public RoleRepository(ConnectionDB connectionDB)
        {
            _connection = connectionDB.GetConnection();
        }

        public async Task<List<RoleResponseDTO>> GetAllRolesAsync() 
        {
            var sql = "SELECT Name, Slug FROM Role";
            
            var roles = (await _connection.QueryAsync<RoleResponseDTO>(sql)).ToList();
            
            return roles;
        }

        public async Task CreateRoleAsync(Role role)
        {
            var sql = "INSERT INTO Role (Name, Slug) VALUES (@Name, @Slug)";
            var parameters = new { role.Name, role.Slug }; 
            await _connection.ExecuteAsync(sql, parameters);

        }

        public async Task DeleteRoleAsync(int id)
        {
            var sql = "DELETE FROM Role WHERE Id = @Id";
            var parameters = new { Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateRoleAsync(int id, Role role)
        {
            var sql = "UPDATE Role SET Name = @Name, Slug = @Slug WHERE Id = @Id";
            var parameters = new { Name = role.Name, Slug = role.Slug, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }
    }
}

