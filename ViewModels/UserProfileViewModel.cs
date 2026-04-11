using AnimePortal.Models;
using Microsoft.AspNet.Identity;
using System.Security.Claims;

namespace AnimePortal.ViewModels
{
    public class UserProfileViewModel
    {
        public AppUser User { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
