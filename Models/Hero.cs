namespace AnimePortal.Models
{
    public class Hero
    {
        public int Id { get; set; }
        public string AnimeName { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public int AnimeId { get; set; } 
        public Anime Anime { get; set; }
    }
}
