using AnimePortal.Models;

public class Favorite
{
    public int Id { get; set; }
    public int AnimeId { get; set; }
    public Anime Anime { get; set; }
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; }
}