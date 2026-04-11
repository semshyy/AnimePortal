using Microsoft.AspNetCore.Identity;

namespace AnimePortal.Models
{
    public class AppUser : IdentityUser

    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? AvatarUrl { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
