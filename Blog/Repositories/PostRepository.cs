using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace Blog.API.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly SqlConnection _connection;
        private readonly ILogger<PostRepository> _logger;

        public PostRepository(ConnectionDB connectionDB, ILogger<PostRepository> logger)
        {
            _connection = connectionDB.GetConnection();
            _logger = logger;
        }

        public async Task<List<PostResponseDTO>> GetAllPostAsync()
        {
            try
            {
                var sql = @"SELECT c.Name AS CategoryName, 
                                   u.Name AS AuthorName, 
                                   p.Title, p.Summary, p.Body, p.Slug, p.CreateDate, p.LastUpdateDate
                                   FROM Post p
                                   join Category c
                                   on p.CategoryId = c.Id
                                   join [User] u
                                   on p.AuthorId = u.Id;";

                var posts = (await _connection.QueryAsync<PostResponseDTO>(sql)).ToList();

                return posts;

            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao buscar post no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar post.");
                throw;
            }

        }
        public async Task CreatePostAsync(Post post, int categoryId, int authorId)
        {
            try
            {
                var sql = "INSERT INTO Post (CategoryId, AuthorId, Title, Summary, Body, Slug, CreateDate, LastUpdateDate) VALUES (@CategoryId, @AuthorId, @Title, @Summary, @Body, @Slug, @CreateDate, @LastUpdateDate)";
                var parameters = new { 
                    CategoryId = categoryId, 
                    AuthorId = authorId, 
                    Title = post.title, 
                    Summary = post.summary, 
                    Body = post.body, 
                    Slug = post.slug, 
                    CreateDate = post.createDate, 
                    LastUpdateDate = post.lastUpdateDate };
                await _connection.ExecuteAsync(sql, parameters);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao criar post no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao criar post.");
                throw;
            }

        }

        public async Task<bool> DeletePostAsync(int id)
        {
            try
            {
                var sql = "DELETE FROM Post WHERE Id = @Id";
                var rows = await _connection.ExecuteAsync(sql, new { Id = id });

                return rows > 0 ? true : false;

            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao deletar post com Id {Id}", id);
                throw;
            }
        }

        public async Task<bool> UpdatePost(int id, List<string> updates, DynamicParameters parameters)
        {
            try
            {

                var sql = $"UPDATE Post SET {string.Join(", ", updates)} WHERE Id = @Id";
                var rows = await _connection.ExecuteAsync(sql, parameters);

                return rows > 0 ? true : false;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao atualizar post com Id {Id}", id);
                throw;
            }
        }

        public async Task<PostResponseDTO> GetPostByIdAsync(int id)
        {
            try
            {
                var sql = @"SELECT c.Name, 
                                   u.Name, 
                                   p.Title, p.Summary, p.Body, p.CreateDate, p.LastUpdateDate
                                   FROM Post p
                                   join Category c
                                   on p.CategoryId = c.Id
                                   join [User] u
                                   on p.AuthorId = u.Id
                                   WHERE p.Id = @Id;";
                var post = await _connection.QueryFirstOrDefaultAsync<PostResponseDTO>(sql, new { Id = id });
                return post;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Erro ao buscar post por Id no banco.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao buscar post por Id.");
                throw;
            }
        }


        public async Task<List<Post>> GetAllPostTag()
        {
            try
            {
                var sql = @"SELECT 
                        c.Name, 
                        u.Name, 
                        p.Title, p.Summary, p.Body, p.Slug, p.CreateData, p.LastUpdateDate,                       
                        t.id, t.Name
                       FROM Post p
                       JOIN Category c ON p.CategoryId = c.Id
                       JOIN [User] u ON p.AuthorId = u.Id
                       JOIN TagPost tp ON tp.PostId = p.Id
                       JOIN Tag t ON tp.TagId = t.Id                      
                ";

                var postLookup = new Dictionary<int, Post>();

                await _connection.QueryAsync<Post, Tag, Post>(
                    sql,
                    (post, tag) =>
                    {
                        if (tag == null) return null;

                        if (!postLookup.TryGetValue(post.id, out var existing))
                        {
                            if (post.tags == null)
                            {
                                post.tags = new List<Tag>();
                            }

                            post.tags.Add(tag);
                            postLookup.Add(post.id, post);
                        }
                        else
                        {
                            if (existing.tags == null)
                            {
                                existing.tags = new List<Tag>();
                            }

                            existing.tags.Add(tag);
                        }

                        return post;
                    },
                    splitOn: "Id"
                );

                return postLookup.Values.ToList();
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

        public async Task<Post> GetPostTag(int id)
        {
            return null;
        }
    }
}


