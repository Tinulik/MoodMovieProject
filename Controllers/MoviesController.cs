using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieMood.Data;
using MovieMood.Models;
using MovieMood.Services;

namespace MovieMood.Controllers;

public class MoviesController : Controller
{
    private const string UserCookieName = "moviemood_uid";

    private readonly IMockAiService _ai;
    private readonly ITmdbService _tmdb;
    private readonly AppDbContext _db;

    public MoviesController(IMockAiService ai, ITmdbService tmdb, AppDbContext db)
    {
        _ai = ai;
        _tmdb = tmdb;
        _db = db;
    }

    private string GetOrCreateUserId()
    {
        if (Request.Cookies.TryGetValue(UserCookieName, out var existing)
            && !string.IsNullOrEmpty(existing))
        {
            return existing;
        }

        var newId = Guid.NewGuid().ToString();
        Response.Cookies.Append(UserCookieName, newId, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            IsEssential = true
        });
        return newId;
    }

    [HttpGet]
    public IActionResult Recommend(string? mood)
    {
        return View(new RecommendViewModel { Mood = mood ?? string.Empty });
    }

    [HttpPost]
    public async Task<IActionResult> Recommend(RecommendViewModel model, bool refresh = false)
    {
        var previousPage = model.Page;
        int newPage;
        do
        {
            newPage = Random.Shared.Next(1, 11);
        }
        while (refresh && newPage == previousPage);

        model.Page = newPage;
        ModelState.Remove(nameof(model.Page));

        var advice = _ai.GetAdvice(model.Mood, model.Genre);
        model.Message = advice.Message;

        model.Movies = await _tmdb.GetMoviesByGenreAsync(model.Genre, model.Page);

        if (model.Movies.Count == 0)
        {
            model.Message += " Не успях да заредя филми. Провери интернет връзката и API ключа.";
        }
        else
        {
            var record = new SearchRecord
            {
                UserId = GetOrCreateUserId(),
                Mood = model.Mood,
                Genre = model.Genre,
                AiMessage = advice.Message,
                MovieTitles = string.Join(", ", model.Movies.Select(m => m.Title))
            };

            _db.SearchRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var userId = Request.Cookies[UserCookieName] ?? string.Empty;

        var records = await _db.SearchRecords
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(records);
    }
}