using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace Blog.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnection _connection;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ConnectionDB connectionDB, ILogger<UserRepository> logger)
        {
            _connection = connectionDB.GetConnection();
            _logger = logger;
        }

        public async Task<List<UserResponseDTO>> GetAllUsersAsync()
        {
            try
            {
                var sql = "SELECT Name, Email, Bio, Image, Slug FROM [User];";

                var users = (await _connection.QueryAsync<UserResponseDTO>(sql)).ToList();

                return users;

            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuários no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar usuários.");
                throw;
            }

        }
        public async Task CreateUserAsync(User user)
        {
            try
            {
                var sql = "INSERT INTO [User] (Name, Email, PasswordHash, Bio, Image, Slug) VALUES (@Name, @Email, @PasswordHash, @Bio, @Image, @Slug)";
                var parameters = new { user.Name, user.Email, user.PasswordHash, user.Bio, user.Image, user.Slug };
                await _connection.ExecuteAsync(sql, parameters);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao criar usuário no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao criar usuário.");
                throw;
            }

        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var sql = "DELETE FROM [User] WHERE Id = @Id";
                var rows = await _connection.ExecuteAsync(sql, new { Id = id });

                return rows > 0 ? true : false;

            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao deletar usuário com Id {Id}", id);
                throw;
            }
        }

        public async Task<bool> UpdateUser(int id, List<string> updates, DynamicParameters parameters)
        {
            try
            {
               

                var sql = $"UPDATE [User] SET {string.Join(", ", updates)} WHERE Id = @Id";
                var rows = await _connection.ExecuteAsync(sql, parameters);

                return rows > 0 ? true : false;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao atualizar usuário com Id {Id}", id);
                throw;
            }
        }


        public async Task<List<User>> GetAllUserRoles()
        {
            try
            {
                var sql = @"SELECT 
                        u.Id, u.Name, u.Email, u.Image, u.Bio,
                        r.Id, r.Name
                    FROM [User] u
                    JOIN UserRole ru ON u.Id = ru.UserId
                    JOIN [Role] r ON ru.RoleId = r.Id
                ";

                var userLookup = new Dictionary<int, User>();

                await _connection.QueryAsync<User, Role, User>(
                    sql,
                    (user, role) =>
                    {
                        if (user == null) return null;

                        if (!userLookup.TryGetValue(user.Id, out var existing))
                        {
                            if (user.roles == null)
                            {
                                user.roles = new List<Role>();
                            }

                            user.roles.Add(role);
                            userLookup.Add(user.Id, user);
                        }
                        else
                        {
                            if (existing.roles == null)
                            {
                                existing.roles = new List<Role>();
                            }

                            existing.roles.Add(role);
                        }

                        return user;
                    },
                    splitOn: "Id"
                );

                return userLookup.Values.ToList();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuários com roles no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar usuários com roles.");
                throw;
            }
        }

        public async Task<User> GetUserRole(int id)
        {
            try
            {
                var sql = @"SELECT 
                        u.Id, u.Name, u.Email, u.Image, u.Bio,
                        r.Id, r.Name
                    FROM [User] u
                    JOIN UserRole ru ON u.Id = ru.UserId
                    JOIN [Role] r ON ru.RoleId = r.Id
                    WHERE u.Id = @Id";

                User user = null;

                await _connection.QueryAsync<User, Role, User>(
                    sql,
                    (u, role) =>
                    {
                        if (user == null)
                        {
                            user = u;
                            user.roles = new List<Role>();
                        }

                        user.roles.Add(role);
                        return user;
                    },
                    new { Id = id },
                    splitOn: "Id"
                );

                return user;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuário com roles no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar usuário com roles.");
                throw;
            }
        }
    }
}


