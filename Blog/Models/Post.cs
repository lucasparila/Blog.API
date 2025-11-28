namespace Blog.API.Models
{
    public class Post
    {
        public int id { get; private set; }
        public int categoryId { get; private set; } 
        public int authorId { get; private set; }
        public string title { get; private set; }
        public string summary { get; private set; }
        public string body { get; private set; }
        public string slug { get; private set; }
        public DateTime createDate { get; private set; }
        public DateTime lastUpdateDate { get; private set; }
        public List<Tag> tags { get; set; } = new List<Tag>();

        public Post() { }

        public Post(int categoryId, int authorId, string title, string summary, string body, string slug)
        {
            this.authorId = authorId;
            this.categoryId = categoryId;
            this.title = title;
            this.summary = summary;
            this.body = body;
            this.slug = slug;
            this.createDate = DateTime.Now;
            this.lastUpdateDate = DateTime.Now;
        }

        public void setlastUpdateDate()
        {
            this.lastUpdateDate = DateTime.Now;
        }

        public void addTags(Tag tag)
        {
            this.tags.Add(tag);
        }
    }
}
