using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

public class HomeController : Controller
{
    private readonly DB db;

    public HomeController(DB db)
    {
        this.db = db;
    }

    // GET: Home/Index
    public IActionResult Index()
    {
        var currentDate = DateTime.Now;
        var currentDateOnly = DateOnly.FromDateTime(currentDate);
        //Recent movie
        var rMovies = db.Movies
                     //.Where(m => m.ReleaseDate >= currentDateOnly.AddDays(-10) && m.ReleaseDate <= currentDateOnly.AddDays(30))
                     .Include(m => m.MovieCategory)
                     .OrderByDescending(m => m.ReleaseDate)
                     .Take(10)
                     .ToList();
        var pMovies = db.Movies
                     .Include(m => m.MovieCategory)
                     .OrderByDescending(m => m.NumOfPurchase)
                     .Take(10)
                     .ToList();

        var model = new
        {
            RMovies = rMovies,
            PMovies = pMovies
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult SearchMovies(string? query)
    {
        // Your logic to fetch the search results based on the query
        var results = db.Movies
                        .Where(m => m.MovieName.Contains(query) || m.MovieCategory.Name.Contains(query))
                        .ToList();

        return Json(results); // Partial view to return the results
    }  

    public ActionResult Login()
    {
        ViewBag.HideLayout = true;
        return View();
    }

    public IActionResult About ()
    {
        return View();
    }

    public IActionResult Faq()
    {
        return View();
    }


}
