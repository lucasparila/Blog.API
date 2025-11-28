namespace Blog.API.Models.DTO
{
    public class UpdatePostDTO
    {
        public int? CategoryId { get; init; }
        public int? AuthorId { get; init; }
        public string? Title { get; init; }
        public string? Summary { get; init; }
        public string? Body { get; init; }
    }
}
