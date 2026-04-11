namespace AnimePortal.Models
{
    public class Anime
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public double? Score { get; set; }
        public int? ScoreCount { get; set; }

        public double? Rating { get; set; }
        public int? RatingCount { get; set; }
        public int? Votes { get; set; }
        public int? Views { get; set; }
        public string? Type { get; set; }
        public string? Studio {  get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? Status { get; set; }
        public string? Duration { get; set; }
        public string? Quality { get; set; }
        public bool IsActive { get; set; }
        public ICollection<AnimeCategory> AnimeCategories { get; set; }=new List<AnimeCategory>();
        public ICollection<Episode> Episodes { get; set; }= new List<Episode>();
        public ICollection<Comment> Comments { get; set; }
        public virtual ICollection<AnimeImage> AnimeImages { get; set; }
    }
}
