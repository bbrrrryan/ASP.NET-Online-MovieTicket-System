using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace Demo.Controllers;

public class AdminController : Controller
{
    private readonly DB db;

    public AdminController(DB db)
    {
        this.db = db;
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

    // GET: Home/Demo1
    public IActionResult Demo1(string? programId)
    {
        ViewBag.Programs = db.Programs;

        var m = db.Students
                  .Where(s => s.ProgramId == programId ||
                              programId == null);

        // TODO
        if (Request.IsAjax())
        {
            return PartialView("_A", m);
        }


        return View(m);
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
    public IActionResult Demo4()
    {
        var c = db.SnackCategories;

        return View(c);
    }


    // GET: Snack/Insert
    public IActionResult CategoryInsert()
    {
        var vm = new SnackCategoryInsertVM
        {
            // Generate the ID if necessary, but usually we let DB auto-generate this
            Name = "", // You can initialize it with an empty string or a default value if needed
        };

        return View(vm);
    }



    [HttpPost]
    public IActionResult CategoryInsert(SnackCategoryInsertVM vm)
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