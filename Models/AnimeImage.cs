using AnimePortal.Models;

public class AnimeImage
{
    public int Id { get; set; }
    public string ImageUrl { get; set; }
    public int AnimeId { get; set; }
    public Anime Anime { get; set; }
}