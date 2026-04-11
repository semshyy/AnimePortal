using AnimePortal.Models;

namespace AnimePortal.ViewModels
{
    public class HomeVM
    {
        public  List<Anime> SliderAnimes{ get; set; }
        public List<Anime> PopularAnimes { get; set; }
        public List<Anime> TopViewedAnimes { get; set; } 
        public List<Anime> TrendingNow {  get; set; }
        public List<Anime> RecentlyAddedShows { get; set; }
        public List<Anime> LiveAction {  get; set; }
        public List<Anime> NewComment { get; set; }




    }
}
