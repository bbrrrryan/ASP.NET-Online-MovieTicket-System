using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers;

public class MovieController : Controller
    
{
    private readonly DB db;
    public MovieController(DB db)
    {
        this.db = db;
    }


    public IActionResult Movies(string categoryName = "All")
    {
        var categories = db.MovieCategories.ToList();
        IQueryable<Movie> moviesQuery = db.Movies.Include(m => m.MovieCategory);

        if (categoryName != "All")
        {
            moviesQuery = moviesQuery.Where(m => m.MovieCategory.Name == categoryName);
        }

        var movies = moviesQuery.ToList();

        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = categoryName;

        // If it's an AJAX request, return only the movie list partial view
        if (Request.IsAjax())
        {
            return PartialView("_MovieList", movies);
        }

        return View(movies);
    }

    public IActionResult MovieInfo(int? id)
    {
        if (id == null)
        {
           return RedirectToAction("Movies");
        }
        var movie =db.Movies
                     .Include(m => m.MovieCategory)
                     .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
           return RedirectToAction("Movies");
        }

        return View(movie);
    }

    public IActionResult MovieShowTime(int? id, string selectedDate)
    {
        if (id == null)
        {
            return RedirectToAction("Movies");
        }

        // Fetch the movie and showtimes
        var movie = db.Movies
            .Include(m => m.ShowTimes)
            .ThenInclude(s => s.Hall)
            .Include(m => m.MovieCategory)
            .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return RedirectToAction("Movies");
        }

        // Sort showtimes
        movie.ShowTimes = movie.ShowTimes
            .OrderBy(s => s.ShowDate)
            .ThenBy(s => s.ShowTimeSpan)
            .ToList();

        // Pass the selected date or default to today
        ViewBag.SelectedDate = string.IsNullOrEmpty(selectedDate)
            ? DateTime.Today
            : DateTime.Parse(selectedDate);

        if (Request.IsAjax())
        {
            return PartialView("_ShowTimeList",movie);
        }

        return View(movie);
    }





}
