using AnimePortal.Models;

namespace AnimePortal.Areas.Admin.ViewModels
{
    public class UserRoleVM
    {
        public AppUser User { get; set; }
        public IEnumerable<string> Roles { get; set; }
    }
}
