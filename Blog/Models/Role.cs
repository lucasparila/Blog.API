namespace Blog.API.Models
{
    public class Role
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Slug { get; private set; } // utilizado para endereçamento 
        public List<User> users { get; private set; } = new List<User>();

        public Role() { }
        public Role(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }

        public string getName()
        {
            return this.Name;
        }
    }
}
