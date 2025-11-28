namespace Blog.API.Models.DTO
{
    public class UpdateUserDTO
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Bio { get; set; }
        public string? Image { get; set; }
        public string? PasswordHash { get; set; }
    }

}
