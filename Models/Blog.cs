namespace AnimePortal.Models
{
    public enum BlogSize
    {
        Large,
        Small
    }
    public class Blog
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public DateTime Date { get; set; }
        public string Link { get; set; }
        public BlogSize Size { get; set; } // Large və Small üçün
        public int? AnimeId { get; set; }
        public virtual Anime Anime { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
        
       
        
    }

