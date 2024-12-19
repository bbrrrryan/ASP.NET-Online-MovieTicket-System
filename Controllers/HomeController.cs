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


        return View(Index);
    }

    // GET: Home/Detail
    public IActionResult Detail(string? id)
    {


        return View(Index);
    }

    // GET: Home/Detail
    public IActionResult movies()
    {


        return View("");
    }

    // GET: Home/Detail
    public IActionResult about()
    {

        return View("");
    }

    // GET: Home/Detail
    public IActionResult contactus()
    {


        return View("");
    }

    // GET: Home/Detail
   

    public ActionResult sign_in()
    {
        ViewBag.HideLayout = true;
        return View();
    }

    // GET: Home/Demo1
    public IActionResult Demo1(string? programId)
    {



        return View("");
    }

    // GET: Home/Demo2
    public IActionResult Demo2(string? name)
    {

        return View("");
    }

    // GET: Home/Demo3
    public IActionResult Demo3(string? sort, string? dir)
    {

        return View("");
    }

    // GET: Home/Demo4
    public IActionResult Demo4(int page = 1)
    {


        return View("");
    }

    // GET: Home/Demo5
    public IActionResult Demo5(string? name, string? sort, string? dir, int page = 1)
    {

        return View("");
    }
}
