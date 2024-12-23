using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

public class SnacksManagementController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;


    public SnacksManagementController(DB db, IWebHostEnvironment en, Helper hp)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
    }
    public IActionResult SnackManagement(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? "";

        var searched = db.Snacks.Where(s => s.SnackName.Contains(name));



        // Get movie names
        ViewBag.SnackName = searched.Select(s => s.SnackName).ToList();

        // Set data for Pie Chart

        // Get Top 5 movies based on NumOfPurchase





        ViewBag.Sort = sort;
        ViewBag.Dir = dir;



        Func<Snack, object> fn = sort switch
        {
            "Name" => s => s.SnackName,
            "Price" => s => s.SnackPrice,
            _ => s => s.SnackName,
        };

        var sorted = dir == "des"
            ? searched.OrderByDescending(fn)
            : searched.OrderBy(fn);

        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        var s = sorted.ToPagedList(page, 10);

        var viewModel = new SnackInsertVM
        {
            Snacks = s,
        };

        if (Request.IsAjax())
        {
            return PartialView("_SnacksTablePartial", viewModel);

        }

        return View("SnackManagement", viewModel);
    }

    [HttpPost]
    public IActionResult SnackManagement(SnackInsertVM vm)
    {
        // Validate Snack Photo
        if (vm.SnackPhotoURL != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.SnackPhotoURL);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("snack", errorMessage);
            }
        }

        // If the model state is valid, save the new snack
        if (ModelState.IsValid)
        {
            var newSnack = new Snack
            {
                SnackName = vm.SnackName,
                SnackPrice = vm.SnackPrice ?? 0.0, // Provide a default value for null
                IsAvailable = vm.IsAvailable ?? false, // Provide a default value for null
                SnackCategoryId = vm.SnackCategoryId ?? 1, // Set default value to 1 if null
                SnackPhotoURL = hp.SavePhoto(vm.SnackPhotoURL, "snack"),
            };

            db.Snacks.Add(newSnack);
            db.SaveChanges();

            TempData["Info"] = "Snack inserted.";
            return RedirectToAction("SnackManagement");
        }

        // Pagination for the snack list
        var pageNumber = vm.Page ?? 1;  // Use the current page or default to 1
        var pageSize = 10; // Define the page size

        // Get the snacks as IPagedList (pagination)
        var pagedSnacks = db.Snacks.OrderBy(s => s.SnackName) // Apply sorting logic here
                                   .ToPagedList(pageNumber, pageSize);

        // Set the Snacks property to the paged list of snacks
        vm.Snacks = pagedSnacks;

        return View("SnackManagement", vm);
    }



}


