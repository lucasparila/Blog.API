namespace Blog.API.Models.DTO
{
    public class CategoryResponseDTO // serão construidos apenas no momento de transferencia de dados, sendo descartados depois
    {
        public string Name { get;  set; }
        public string Slug { get; set; }
    }
}
