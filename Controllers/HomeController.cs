using Microsoft.AspNetCore.Mvc;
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
        // Get the "Recent" and "Popular" category IDs in a single query
        var categoryIds = db.MovieCategories
            .Where(c => c.Name == "Recent" || c.Name == "Popular")
            .ToDictionary(c => c.Name, c => c.MovieCategoryId);

        // Fetch movies for both categories in one go and group by category
        var recentMovies = db.Movies
            .Where(m => m.MovieCategoryId == categoryIds["Recent"])
            .ToList();

        var popularMovies = db.Movies
            .Where(m => m.MovieCategoryId == categoryIds["Popular"])
            .ToList();

        // Pass both lists to the view in a single object
        var model = new
        {
            RecentMovies = recentMovies,
            PopularMovies = popularMovies
        };

        return View(model);
    }


    // GET: Home/Detail
    public IActionResult Detail(string? id)
    {
        var m = db.Students.Find(id);

        if (m == null)
        {
            return RedirectToAction("Index");
        }

        return View(m);
    }

    // GET: Home/Detail
    public IActionResult movies()
    {
        var m = db.Students;



        return View(m);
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
