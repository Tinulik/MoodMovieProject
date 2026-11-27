namespace MovieMood.Models;

public class RecommendViewModel
{
    public string Mood { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string? Message { get; set; }

    public List<Movie> Movies { get; set; } = new();
    
    public int Page { get; set; } = 1;

}