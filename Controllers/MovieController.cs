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

}
