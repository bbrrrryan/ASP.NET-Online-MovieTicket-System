using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers;

[Authorize(Roles = "Admin")]
public class CategoryManagementController : Controller
{
    private readonly DB db;

    public CategoryManagementController(DB db)
    {
        this.db = db;
    }

    // GET: CategoryManagement
    public IActionResult Index()
    {
        var categories = db.MovieCategories.ToList();

        if (TempData["Info"] == null) // 仅在没有成功消息时显示欢迎信息
        {
            TempData["Info"] = "Welcome to Movie Category Management. You can manage all categories here.";
        }

        return View(categories);
    }

    // GET: CategoryManagement/Edit/{id}
    public IActionResult Edit(int id)
    {
        var category = db.MovieCategories.FirstOrDefault(c => c.MovieCategoryId == id);

        if (category == null)
        {
            TempData["Info"] = "The category you are trying to edit does not exist.";
            return RedirectToAction("Index");
        }

        TempData["Info"] = "Edit the details of the selected category below.";
        return View(category);
    }

    // POST: CategoryManagement/Edit/{id}
    [HttpPost]
    public IActionResult Edit(int id, MovieCategory updatedCategory)
    {
        var category = db.MovieCategories.FirstOrDefault(c => c.MovieCategoryId == id);

        if (category == null)
        {
            TempData["Info"] = "The category you are trying to edit does not exist.";
            return RedirectToAction("Index");
        }

        if (ModelState.IsValid)
        {
            category.Name = updatedCategory.Name;
            db.SaveChanges();

            TempData["Info"] = "Category updated successfully.";
            return RedirectToAction("Index");
        }

        TempData["Info"] = "There was an issue with your submission. Please try again.";
        return View(updatedCategory);
    }

    // POST: CategoryManagement/Delete/{id}
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var category = db.MovieCategories.FirstOrDefault(c => c.MovieCategoryId == id);

        if (category != null)
        {
            db.MovieCategories.Remove(category);
            db.SaveChanges();

            TempData["Info"] = "Category deleted successfully.";
        }
        else
        {
            TempData["Info"] = "The category you are trying to delete does not exist.";
        }

        return RedirectToAction("Index");
    }

    // GET: CategoryManagement/Create
    public IActionResult Create()
    {
        TempData["Info"] = "Fill in the details below to create a new category.";
        return View();
    }

    // POST: CategoryManagement/Create
    [HttpPost]
    public IActionResult Create(MovieCategory newCategory)
    {
        if (ModelState.IsValid)
        {
            db.MovieCategories.Add(newCategory);
            db.SaveChanges();

            TempData["Info"] = "Category added successfully.";
            return RedirectToAction("Index");
        }

        TempData["Info"] = "There was an issue with your submission. Please try again.";
        return View(newCategory);
    }
}
