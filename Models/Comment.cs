namespace AnimePortal.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsApproved { get; set; } = false;
      
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public int? AnimeId { get; set; }
        public Anime Anime { get; set; }

        public int? EpisodeId { get; set; }
        public Episode Episode { get; set; }
        public int? BlogId { get; set; }
        public Blog Blog { get; set; }

    }
}
