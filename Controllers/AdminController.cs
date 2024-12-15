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





    public IActionResult MovieManagement(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? ""; // Sanitize the name input

        var searched = db.Movies.Include(m => m.MovieCategory)
                                .Where(m => m.MovieName.Contains(name));

        // Sorting
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;

        Func<Movie, object> fn = sort switch
        {
            "Name" => m => m.MovieName,
            "Duration" => m => m.Duration,
            "Price" => m => m.Price,
            "Category" => m => m.MovieCategory.Name,
            "Description" => m => m.Description,
            "Trailer" => m => m.Trailer,
            _ => m => m.MovieName, // Default sort by MovieName
        };

        var sorted = dir == "des"
            ? searched.OrderByDescending(fn)
            : searched.OrderBy(fn);

        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var m = sorted.ToPagedList(page, 10);
        var movieCategories = db.MovieCategories.ToList();

        var viewModel = new MovieInsertVM
        {
            Movies = m,
            MovieCategories = movieCategories
        };

        if (Request.IsAjax())
        {
            // Return partial view for AJAX requests
            return PartialView("Movie/_MoviesTablePartial", viewModel);
        }

        // Return full view for normal requests
        return View("Movie/MovieManagement", viewModel);
    }






    [HttpPost]
    public IActionResult MovieManagement(MovieInsertVM vm)
    {
        if (vm.Image != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.Image);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("Image", errorMessage);
            }
        }

        if (ModelState.IsValid)
        {
            var newMovie = new Movie
            {
                MovieName = vm.MovieName,
                Duration = vm.Duration,
                Description = vm.Description,
                Price = vm.Price,
                Trailer = vm.Trailer,
                MovieCategoryId = vm.Category,
                Image = hp.SavePhoto(vm.Image, "movies")
            };

            db.Movies.Add(newMovie);
            db.SaveChanges();

            TempData["Info"] = "Movie inserted.";
            return RedirectToAction("Index");
        }

        // Instead of ToList(), use ToPagedList to get IPagedList<Movie>
        var pageNumber = vm.Page ?? 1;  // Use the current page or default to 1
        var pageSize = 10; // Define the page size

        // Get the movies as IPagedList (pagination)
        var pagedMovies = db.Movies.Include(m => m.MovieCategory)
                                   .OrderBy(m => m.MovieName) // You can apply your sorting logic here
                                   .ToPagedList(pageNumber, pageSize);

        // Set the Movies property to the paged list of movies
        vm.Movies = pagedMovies;

        return View("Movie/MovieManagement", vm);
    }


    public IActionResult MovieUpdate(int id)
    {
        var movie = db.Movies.Include(m => m.MovieCategory).FirstOrDefault(m => m.MovieId == id);
        var categories = db.MovieCategories.ToList();

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        var model = new MovieUpdateVM
        {
            MovieId = movie.MovieId,
            MovieName = movie.MovieName,
            Duration = movie.Duration,
            Description = movie.Description,
            Price = movie.Price,
            Trailer = movie.Trailer,
            Category = movie.MovieCategoryId,
            ExistingImagePath = movie.Image,
            MovieCategories = categories
        };

        return View("Movie/MovieUpdate", model);
    }


    // POST: Movie/UpdateMovie
    [HttpPost]
    public IActionResult UpdateMovie(MovieUpdateVM vm)
    {
        var movie = db.Movies.Find(vm.MovieId);

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        if (vm.ImageURL != null)
        {
            // TODO
            hp.DeletePhoto(movie.Image, "movies");
            movie.Image = hp.SavePhoto(vm.ImageURL, "movies");
        }

        if (ModelState.IsValid)
        {
            // 更新电影信息
            movie.MovieName = vm.MovieName;
            movie.Duration = vm.Duration;
            movie.Description = vm.Description;
            movie.Price = vm.Price;
            movie.Trailer = vm.Trailer;
            movie.MovieCategoryId = vm.Category;

            // 处理图片上传
            if (vm.ImageURL != null)
            {
                hp.DeletePhoto(movie.Image, "movies");
                movie.Image = hp.SavePhoto(vm.ImageURL, "movies");
            }

            // 保存到数据库
            db.SaveChanges();

            TempData["Info"] = "Movie updated successfully.";
            return RedirectToAction("Index");
        }

        // 如果有验证错误，重新返回编辑页面
        vm.Image = movie.Image;  // 保持当前图片
        return View(vm);
    }

    // POST: Product/Delete
    [HttpPost]
    public IActionResult MovieDelete(int? id)
    {
        var movie = db.Movies.Find(id);

        if (movie != null)
        {
            // TODO
            hp.DeletePhoto(movie.Image, "movies");
            db.Movies.Remove(movie);
            db.SaveChanges();

            TempData["Info"] = "Movies deleted.";
        }

        return RedirectToAction("Index");
    }


    [HttpPost]
    public IActionResult MovieCategoryInsert(string Name)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction("MovieManagement");
        }

        var category = new MovieCategory
        {
            Name = Name
        };

        db.MovieCategories.Add(category);
        db.SaveChanges();

        TempData["Info"] = "Category added successfully.";
        return RedirectToAction("MovieManagement");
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
