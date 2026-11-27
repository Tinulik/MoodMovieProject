using System.Net.Http.Json;
using System.Text.Json.Serialization;
using MovieMood.Models;

namespace MovieMood.Services;

public class TmdbResponse
{
    [JsonPropertyName("results")]
    public List<TmdbMovie> Results { get; set; } = new();
}

public class TmdbMovie
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("overview")]
    public string Overview { get; set; } = string.Empty;

    [JsonPropertyName("release_date")]
    public string ReleaseDate { get; set; } = string.Empty;

    [JsonPropertyName("vote_average")]
    public double VoteAverage { get; set; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }
}

public interface ITmdbService
{
    Task<List<Movie>> GetMoviesByGenreAsync(string genre, int page = 1);
    Task<List<Movie>> GetNowPlayingAsync();
    Task<List<Movie>> DiscoverAsync(string filters);
    
}


public class TmdbService : ITmdbService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    private static readonly Dictionary<string, int> GenreIds = new()
    {
        ["Комедия"] = 35,
        ["Екшън"] = 28,
        ["Драма"] = 18,
        ["Ужаси"] = 27,
        ["Фантастика"] = 878,
        ["Романтика"] = 10749
    };

    public TmdbService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["Tmdb:ApiKey"] ?? string.Empty;
    }

    public async Task<List<Movie>> GetMoviesByGenreAsync(string genre, int page = 1)
    {
        if (!GenreIds.TryGetValue(genre, out var genreId))
        {
            return new List<Movie>();
        }

        var url = $"discover/movie?api_key={_apiKey}&with_genres={genreId}" +
                  $"&language=bg-BG&sort_by=popularity.desc&vote_count.gte=200&page={page}";


        try
        {
            var response = await _http.GetFromJsonAsync<TmdbResponse>(url);

            return response?.Results
                .OrderBy(_ => Random.Shared.Next())
                .Take(6)
                .Select(m => new Movie
                {
                    Id = m.Id,
                    Title = m.Title,
                    Overview = m.Overview,
                    ReleaseDate = m.ReleaseDate,
                    Rating = m.VoteAverage,
                    PosterUrl = string.IsNullOrEmpty(m.PosterPath)
                        ? string.Empty
                        : $"https://image.tmdb.org/t/p/w500{m.PosterPath}"
                })
                .ToList() ?? new List<Movie>();
        }
        catch (HttpRequestException)
        {
            return new List<Movie>();
        }
    }

    public async Task<List<Movie>> GetNowPlayingAsync()
        {
            var url = $"movie/now_playing?api_key={_apiKey}&language=bg-BG&region=BG&page=1";

            try
            {
                var response = await _http.GetFromJsonAsync<TmdbResponse>(url);

                return response?.Results
                    .Where(m => !string.IsNullOrEmpty(m.PosterPath))
                    .Take(6)
                    .Select(m => new Movie
                    {
                        Id = m.Id,
                        Title = m.Title,
                        Overview = m.Overview,
                        ReleaseDate = m.ReleaseDate,
                        Rating = m.VoteAverage,
                        PosterUrl = $"https://image.tmdb.org/t/p/w500{m.PosterPath}"
                    })
                    .ToList() ?? new List<Movie>();
            }
            catch (HttpRequestException)
            {
                return new List<Movie>();
            }
        }
    
        public async Task<List<Movie>> DiscoverAsync(string filters)
        {
            var url = $"discover/movie?api_key={_apiKey}&language=bg-BG&{filters}&page=1";

            try
            {
                var response = await _http.GetFromJsonAsync<TmdbResponse>(url);

                return response?.Results
                    .Where(m => !string.IsNullOrEmpty(m.PosterPath))
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(6)
                    .Select(m => new Movie
                    {
                        Id = m.Id,
                        Title = m.Title,
                        Overview = m.Overview,
                        ReleaseDate = m.ReleaseDate,
                        Rating = m.VoteAverage,
                        PosterUrl = $"https://image.tmdb.org/t/p/w500{m.PosterPath}"
                    })
                    .ToList() ?? new List<Movie>();
            }
            catch (HttpRequestException)
            {
                return new List<Movie>();
            }
        }
    }
