using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieMood.Models;
using MovieMood.Services;

namespace MovieMood.Controllers;

public class HomeController : Controller
{
    private readonly ITmdbService _tmdb;

    public HomeController(ITmdbService tmdb)
    {
        _tmdb = tmdb;
    }

    public async Task<IActionResult> Index()
    {
        var (title, subtitle, filters) = GetSeason(DateTime.Now);

        var nowPlayingTask = _tmdb.GetNowPlayingAsync();
        var seasonalTask = _tmdb.DiscoverAsync(filters);
        await Task.WhenAll(nowPlayingTask, seasonalTask);

        var model = new HomeViewModel
        {
            NowPlaying = nowPlayingTask.Result,
            SeasonTitle = title,
            SeasonSubtitle = subtitle,
            SeasonMovies = seasonalTask.Result
        };

        return View(model);
    }

    private static (string Title, string Subtitle, string Filters) GetSeason(DateTime now)
    {
        if ((now.Month == 11 && now.Day >= 20) || now.Month == 12 || (now.Month == 1 && now.Day <= 6))
        {
            return ("Коледно настроение",
                    "Топли филми за дългите зимни вечери.",
                    "with_keywords=207317&sort_by=popularity.desc&vote_count.gte=300");
        }

        if (now.Month >= 6 && now.Month <= 8)
        {
            return ("Лято е!",
                    "Романси и приключения за топлите вечери.",
                    "with_genres=10749%7C12&sort_by=popularity.desc&vote_count.gte=500");
        }

        if (now.Month == 10)
        {
            return ("Нещо страшно за Хелоуин",
                    "Ужаси за смелите.",
                    "with_genres=27&sort_by=popularity.desc&vote_count.gte=500");
        }

        if (now.Month == 2)
        {
            return ("За Свети Валентин",
                    "Романтика за двама.",
                    "with_genres=10749&sort_by=popularity.desc&vote_count.gte=500");
        }

        return ("Филми, които не остаряват",
                "Най-високо оценените филми на всички времена.",
                "sort_by=vote_average.desc&vote_count.gte=5000");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}