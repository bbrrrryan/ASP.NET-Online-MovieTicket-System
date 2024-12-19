using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

public class AdminController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;

    public AdminController(DB db, IWebHostEnvironment en, Helper hp)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
    }

    // GET: Home/Index
    public IActionResult Index()
    {
        return View(Index);
    }

    public IActionResult SnackManagement()
    {
        var categories = db.SnackCategories.ToList();
        return View("Snack/SnackManagement", categories);
    }

    public IActionResult SnackCategoryInsert()
    {
        var vm = new SnackCategoryInsertVM
        {
            Name = ""
        };

        return View("Snack/CategoryInsert", vm);
    }

    [HttpPost]
    public IActionResult SnackCategoryInsert(SnackCategoryInsertVM vm)
    {
        if (ModelState.IsValid)
        {
            db.SnackCategories.Add(new SnackCategory { SnackCategoryName = vm.Name });
            db.SaveChanges();

            TempData["Info"] = "Category inserted.";
            return RedirectToAction("Index");
        }

        return View("Snack/CategoryInsert", vm);
    }

}
