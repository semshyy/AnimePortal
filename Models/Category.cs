using System.ComponentModel.DataAnnotations;

namespace AnimePortal.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = null!;
        public ICollection<AnimeCategory> AnimeCategories { get; set; }=new List<AnimeCategory>();
    }
}
