namespace Blog.API.Models.DTO
{
    public class PostResponseDTO
    {
        public string CategoryName { get; init; }
        public string AuthorName { get; init; }
        public string Title { get; init; }
        public string Summary { get; init; }
        public string Body { get; init; }
        public string Slug { get; init; }
        public DateTime CreateDate { get; init; }
        public DateTime LastUpdateDate { get; init; }
    }
}
