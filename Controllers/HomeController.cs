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
                     .Where(m => m.ReleaseDate >= currentDateOnly.AddDays(-30) && m.ReleaseDate <= currentDateOnly.AddDays(30))
                     .Include(m => m.MovieCategory)
                     .OrderBy(m => m.ReleaseDate)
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
    public IActionResult SearchMovies(string? name)
    {
        // Your logic to fetch the search results based on the query
        var results = db.Movies
                        .Where(m => m.MovieName.Contains(name))
                        .ToList();

        return Json(results); // Partial view to return the results
    }


    // GET: Home/Detail
    public IActionResult about()
    {


        var m = db.Students;

        return View(m);
    }

    // GET: Home/Detail
    public IActionResult contactus()
    {
        var m = db.Students;
        return View(m);
    }

    // GET: Home/Detail
   

    public ActionResult sign_in()
    {
        ViewBag.HideLayout = true;
        return View();
    }


}
