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
        var students = db.Students.ToList();
        return View(students);
    }

    // GET: Home/Detail
    public IActionResult Detail(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToAction("Index");
        }

        var student = db.Students.Find(id);
        if (student == null)
        {
            return RedirectToAction("Index");
        }

        return View(student);
    }




    


    public IActionResult Demo2(string? name)
    {
        name = name?.Trim() ?? "";
        var students = db.Students.Where(s => s.Name.Contains(name));

        if (Request.IsAjax())
        {
            return PartialView("_A", students);
        }

        return View(students);
    }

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
            _ => s => s.Id
        };

        var students = dir == "des" ? db.Students.OrderByDescending(fn) : db.Students.OrderBy(fn);

        if (Request.IsAjax())
        {
            return PartialView("_B", students);
        }

        return View(students);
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

    public IActionResult Demo5(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? "";
        var searched = db.Students.Where(s => s.Name.Contains(name));

        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Student, object> fn = sort switch
        {
            "Id" => s => s.Id,
            "Name" => s => s.Name,
            "Gender" => s => s.Gender,
            "Program" => s => s.ProgramId,
            _ => s => s.Id
        };

        var sorted = dir == "des" ? searched.OrderByDescending(fn) : searched.OrderBy(fn);

        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var pagedStudents = sorted.ToPagedList(page, 10);

        if (page > pagedStudents.PageCount && pagedStudents.PageCount > 0)
        {
            return RedirectToAction(null, new { name, sort, dir, page = pagedStudents.PageCount });
        }

        if (Request.IsAjax())
        {
            return PartialView("_D", pagedStudents);
        }

        return View(pagedStudents);
    }
}
