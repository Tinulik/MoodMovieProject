namespace MovieMood.Models;

public class SearchRecord
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Mood { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string AiMessage { get; set; } = string.Empty;
    public string MovieTitles { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}