using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnection _connection;

        public UserRepository(ConnectionDB connectionDB)
        {
            _connection = connectionDB.GetConnection();
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync() 
        {
            var sql = "SELECT Name, Email, Bio, Image, Slug FROM [User];";
            
            var users = (await _connection.QueryAsync<UserResponseDTO>(sql)).ToList();
            
            return users;
        }

        public async Task CreateUserAsync(User user)
        {
            var sql = "INSERT INTO User (Name, Email, PasswordHash, Bio, Image, Slug) VALUES (@Name, @Email, @PasswordHash, @Bio, @Image, @Slug)";
            var parameters = new { user.Name, user.Email, user.PasswordHash, user.Bio, user.Image, user.Slug }; 
            await _connection.ExecuteAsync(sql, parameters);

        }

        public async Task DeleteUserAsync(int id)
        {
            var sql = "DELETE FROM User WHERE Id = @Id";
            var parameters = new { Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateUserPasswordAsync(string senha, int id)
        {
            var sql = "UPDATE User SET Senha = @Senha WHERE Id = @Id";
            var parameters = new { Senha = senha, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateUserImageAsync(string image, int id)
        {
            var sql = "UPDATE User SET Senha = @Image WHERE Id = @Id";
            var parameters = new { Image = image, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateUserBioAsync(string bio, int id)
        {
            var sql = "UPDATE User SET Bio = @Bio WHERE Id = @Id";
            var parameters = new { Bio = bio, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }
    }
}

