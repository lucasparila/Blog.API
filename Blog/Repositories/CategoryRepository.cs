using Blog.API.Data;
using Blog.API.Models;
using Blog.API.Models.DTO;
using Blog.API.Repositories.InterfacesRepository;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Blog.API.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly SqlConnection _connection;

        public CategoryRepository(ConnectionDB connectionDB)
        {
            _connection = connectionDB.GetConnection();
        }

        public async Task<List<CategoryResponseDTO>> GetAllCategoriesAsync() // A Task trabalha com poll de threads para não travar a aplicação. Ele fica aguardando a resposta de uma requisição sem travar a aplicação.
        {
            var sql = "SELECT Name, Slug FROM Category";
            //var categories = new List<Category>();


            //await _connection.OpenAsync();
            // usando dapper
            var categories = (await _connection.QueryAsync<CategoryResponseDTO>(sql)).ToList();

            //usando ADO Net
            //while (reader.Read())
            //{
            //    var category = new Category
            //    (
            //        reader["Name"].ToString(),
            //        reader["Slug"].ToString()

            //    );
            //    categories.Add(category);
            //}
            return categories;

        }

        public async Task CreateCategoryAsync(Category category)
        {
            var sql = "INSERT INTO Category (Name, Slug) VALUES (@Name, @Slug)";
            var parameters = new { category.Name, category.Slug }; // objeto anônimo criado com base na estrutura da classe Category

            await _connection.ExecuteAsync(sql, parameters);

        }

        public async Task DeleteCategoryAsync(int id)
        {
            var sql = "DELETE FROM Category WHERE Id = @Id";
            var parameters = new { Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }

        public async Task UpdateCategoryAsync(int id, Category category)
        {
            var sql = "UPDATE Category SET Name = @Name, Slug = @Slug WHERE Id = @Id";
            var parameters = new { Name = category.Name, Slug = category.Slug, Id = id };
            await _connection.ExecuteAsync(sql, parameters);
        }
    }
}
