using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

//[Authorize(Roles = "Admin")] // 限制整个控制器仅管理员可访问
public class MoviesManagementController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;
    public MoviesManagementController(DB db, IWebHostEnvironment en, Helper hp)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
    }

    //[Authorize(Roles = "Admin")] // 限制整个控制器仅管理员可访问
    public IActionResult MovieManagement(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? "";

        var searched = db.Movies.Include(m => m.MovieCategory)
                                .Where(m => m.MovieName.Contains(name));

        // Add chart data: Get NumOfPurchase for the movies
        ViewBag.PurchasesData = searched.Select(m => m.NumOfPurchase).ToList();

        // Get movie names
        ViewBag.MovieNames = searched.Select(m => m.MovieName).ToList();

        // Set data for Pie Chart
        ViewBag.TotalRevenue = searched.Sum(m => m.Price * m.NumOfPurchase);

        // Get Top 5 movies based on NumOfPurchase
        ViewBag.TopMovies = searched
            .OrderByDescending(m => m.NumOfPurchase)
            .Take(5)
            .Select(m => new
            {
                m.MovieName,
                m.NumOfPurchase,
                m.MovieBanner, // 添加 MovieBanner 属性
                m.Price        // 添加 Price 属性
            })
            .ToList();




        var latestMovie = db.Movies
                            .Where(m => m.ReleaseDate >= DateOnly.FromDateTime(DateTime.Now))
                            .OrderBy(m => m.ReleaseDate)
                            .FirstOrDefault();

        ViewBag.Sort = sort;
        ViewBag.Dir = dir;


        ViewBag.LatestMovie = latestMovie;

        Func<Movie, object> fn = sort switch
        {
            "Name" => m => m.MovieName,
            "Duration" => m => m.Duration,
            "Price" => m => m.Price,
            "Category" => m => m.MovieCategory.Name,
            "Description" => m => m.Description,
            "Trailer" => m => m.Trailer,
            "Num Of Purchase" => m => m.NumOfPurchase,
            "ReleaseDate" => m => m.ReleaseDate,
            _ => m => m.MovieName,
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
            return PartialView("_MoviesTablePartial", viewModel);

        }

        return View("MovieManagement", viewModel);
    }



    [HttpPost]
    public IActionResult MovieManagement(MovieInsertVM vm)
    {
        if (vm.Banner != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.Banner);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("banner", errorMessage);
            }
        }

        if (vm.Poster != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.Poster);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("poster", errorMessage);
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
                NumOfPurchase = vm.NumOfPurchase,
                ReleaseDate = vm.ReleaseDate,
                MovieBanner = hp.SaveMovie(vm.Banner, "banner"),
                MoviePoster = hp.SaveMovie(vm.Poster, "poster"),
            };

            db.Movies.Add(newMovie);
            db.SaveChanges();

            TempData["Info"] = "Movie inserted.";
            return RedirectToAction("MovieManagement");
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

        return View("MovieManagement", vm);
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
            ReleaseDate = movie.ReleaseDate,
            Banner = movie.MovieBanner, // 当前banner路径
            Poster = movie.MoviePoster, // 当前poster路径
            ExistingBannerPath = movie.MovieBanner, // 传递现有的banner路径
            ExistingPosterPath = movie.MoviePoster, // 传递现有的poster路径
            MovieCategories = categories
        };

        return View("MovieUpdate", model);
    }

    [HttpPost]
    public IActionResult UpdateMovie(MovieUpdateVM vm)
    {
        var movie = db.Movies.Find(vm.MovieId);

        if (movie == null)
        {
            return RedirectToAction("Index");
        }

        if (vm.BannerURL != null)
        {
            hp.DeletePhoto(movie.MovieBanner, "banner");
            movie.MovieBanner = hp.SaveMovie(vm.BannerURL, "banner");
        }

        if (vm.PosterURL != null)
        {
            hp.DeletePhoto(movie.MoviePoster, "poster");
            movie.MoviePoster = hp.SaveMovie(vm.PosterURL, "poster");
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
            movie.NumOfPurchase = vm.NumOfPurchase;
            movie.ReleaseDate = vm.ReleaseDate;

            // 处理图片上传
            if (vm.BannerURL != null)
            {
                hp.DeletePhoto(movie.MovieBanner, "banner");
                movie.MovieBanner = hp.SaveMovie(vm.BannerURL, "banner");
            }

            if (vm.PosterURL != null)
            {
                hp.DeletePhoto(movie.MoviePoster, "poster");
                movie.MoviePoster = hp.SaveMovie(vm.PosterURL, "poster");
            }

            // 保存到数据库
            db.SaveChanges();

            TempData["Info"] = "Movie updated successfully.";
            return RedirectToAction("MovieManagement");
        }

        // 如果有验证错误，重新返回编辑页面
        vm.Banner = movie.MovieBanner;  // 保持当前图片
        vm.Poster = movie.MoviePoster;  // 保持当前图片
        return View(vm);
    }


    // POST: Product/Delete
    [HttpPost]
    public IActionResult MovieDelete(int? id)
    {
        var movie = db.Movies.Find(id);

        if (movie != null)
        {
            // Delete associated photos
            hp.DeletePhoto(movie.MovieBanner, "banner");
            hp.DeletePhoto(movie.MoviePoster, "poster");

            // Remove the movie from the database
            db.Movies.Remove(movie);
            db.SaveChanges();

            TempData["Info"] = "Movies deleted.";
        }

        return RedirectToAction("MovieManagement");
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
}