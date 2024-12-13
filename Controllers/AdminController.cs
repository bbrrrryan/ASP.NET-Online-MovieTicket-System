using Demo.Models;
using Microsoft.AspNetCore.Mvc;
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
        var m = db.Students;

        return View(m);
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


    // GET: MovieManagement
    public IActionResult MovieManagement()
    {
        var model = new MovieInsertVM();  // Create a new instance of MovieInsertVM
        return View("Movie/MovieManagement", model);  // Pass the correct model to the view
    }

    // POST: MovieManagement
    [HttpPost]
    public IActionResult MovieManagement(MovieInsertVM vm)
    {
        // Check if the model is valid for the "Image" property
        if (vm.Image != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.Image);
            if (errorMessage != "")
            {
                // Add a model error for the "Image" property if there's an issue with the photo
                ModelState.AddModelError("Image", errorMessage);
            }
        }

        // Now check if the whole model state is valid (including the "Image" validation)
        if (ModelState.IsValid)
        {
            // Add movie to the database
            db.Movies.Add(new Movie()
            {
                MovieName = vm.MovieName,
                Duration = vm.Duration,
                Description = vm.Description,
                Price = vm.Price,
                Trailer = vm.Trailer,
                MovieCategoryId = vm.Category,
                Image = hp.SavePhoto(vm.Image, "movies"),
            });
            db.SaveChanges();

            TempData["Info"] = "Movie inserted.";
            return RedirectToAction("Index");
        }

        return View(vm);
    }




    // GET: Home/Demo2
    public IActionResult Demo2(string? name)
    {
        name = name?.Trim() ?? "";

        var m = db.Students
                  .Where(s => s.Name.Contains(name));

        // TODO
        if (Request.IsAjax())
        {
            return PartialView("_A", m);
        }

        return View(m);
    }

    // GET: Home/Demo3
    public IActionResult Demo3(string? sort, string? dir)
    {
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Student, object> fn = sort switch
        {
            "Id" => s => s.Id,
            "Name" => s => s.Name,
            "Gender" => s => s.Gender,
            "Program" => s => s.ProgramId,
            _ => s => s.Id,
        };

        var m = dir == "des" ?
                db.Students.OrderByDescending(fn) :
                db.Students.OrderBy(fn);

        // TODO
        if (Request.IsAjax())
        {
            return PartialView("_B", m);
        }

        return View(m);
    }

    // GET: Home/Demo4
    public IActionResult SnackManagement()
    {
        var c = db.SnackCategories;
        return View("Snack/SnackManagement", c);  // 指定 Snack 文件夹中的 SnackManagement.cshtml
    }



    // GET: Snack/Insert
    public IActionResult SnackCategoryInsert()
    {
        var vm = new SnackCategoryInsertVM
        {
            Name = "",
        };

        return View("Snack/CategoryInsert", vm);  // 指定 Snack 文件夹中的 CategoryInsert.cshtml
    }




    [HttpPost]
    public IActionResult SnackCategoryInsert(SnackCategoryInsertVM vm)
    {
        // Model validation is already handled by data annotations
        if (ModelState.IsValid)
        {
            // Add new SnackCategory, letting the database handle the ID generation
            db.SnackCategories.Add(new SnackCategory()
            {
                SnackCategoryName = vm.Name, // Only set Name, let ID be generated automatically
            });

            // Save changes to the database
            db.SaveChanges();

            // Set TempData to show a success message
            TempData["Info"] = "Category inserted.";

            // Redirect to the Index action
            return RedirectToAction("Index");
        }

        // If the model is invalid, return the same view with the validation errors
        return View(vm);
    }






    // GET: Home/Demo5
    public IActionResult Demo5(string? name, string? sort, string? dir, int page = 1)
    {
        // (1) Searching ------------------------
        ViewBag.Name = name = name?.Trim() ?? "";

        var searched = db.Students.Where(s => s.Name.Contains(name));

        // (2) Sorting --------------------------
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Student, object> fn = sort switch
        {
            "Id" => s => s.Id,
            "Name" => s => s.Name,
            "Gender" => s => s.Gender,
            "Program" => s => s.ProgramId,
            _ => s => s.Id,
        };

        var sorted = dir == "des" ?
                     searched.OrderByDescending(fn) :
                     searched.OrderBy(fn);

        // (3) Paging ---------------------------
        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var m = sorted.ToPagedList(page, 10);

        if (page > m.PageCount && m.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, page = m.PageCount });
        }

        if (Request.IsAjax())
        {
            return PartialView("_D", m);
        }

        return View(m);
    }

}