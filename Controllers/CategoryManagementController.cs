using Demo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers
{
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
            return View(categories);
        }

        // GET: CategoryManagement/Edit/{id}
        public IActionResult Edit(int id)
        {
            var category = db.MovieCategories.FirstOrDefault(c => c.MovieCategoryId == id);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            return View(category);
        }

        // POST: CategoryManagement/Edit/{id}
        [HttpPost]
        public IActionResult Edit(int id, MovieCategory updatedCategory)
        {
            var category = db.MovieCategories.FirstOrDefault(c => c.MovieCategoryId == id);

            if (category == null)
            {
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                category.Name = updatedCategory.Name;
                db.SaveChanges();

                TempData["Info"] = "Category updated successfully.";
                return RedirectToAction("Index");
            }

            return View(updatedCategory);
        }

        // GET: CategoryManagement/Delete/{id} (this can be removed)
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

            return RedirectToAction("Index");
        }

        // GET: CategoryManagement/Create
        public IActionResult Create()
        {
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

            return View(newCategory);
        }
    }
}
