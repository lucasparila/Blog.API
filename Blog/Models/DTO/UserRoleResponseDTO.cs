namespace Blog.API.Models.DTO
{
    public class UserRoleResponseDTO
    {
       
        public string Name { get; set; }
        public string Email { get; set; }
        public string Image { get; set; }
        public string Bio { get; set; }
        public string RoleName { get; set; }

        public UserRoleResponseDTO(string name, string email, string image, string bio)
        {
            Name = name;
            Email = email;
            Image = image;
            Bio = bio;
        }
    }
}
