using System.Text.Json.Serialization;

namespace Blog.API.Models
{
    //DTO - objeto que contém apenas as informações que serão trafegadas, com base na classe
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get;  private set; }
        public string Slug { get; private set; } // utilizado para endereçamento 

      
        public Category(string name, string slug)
        {
            Name = name;
            Slug = slug;
        }
    }
}
