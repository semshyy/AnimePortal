namespace AnimePortal.Models
{
    public class Episode
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int EpisodeNumber { get; set; }
        public string VideoUrl { get; set; }
        public int AnimeId { get; set; }
        public Anime Anime { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}
