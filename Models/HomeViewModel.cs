namespace MovieMood.Models;

public class HomeViewModel
{
    public List<Movie> NowPlaying { get; set; } = new();
    public string SeasonTitle { get; set; } = string.Empty;
    public string SeasonSubtitle { get; set; } = string.Empty;
    public List<Movie> SeasonMovies { get; set; } = new();
}