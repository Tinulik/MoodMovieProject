namespace MovieMood.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
    public string ReleaseDate { get; set; } = string.Empty;
    public double Rating { get; set; }
    public string PosterUrl { get; set; } = string.Empty;
}