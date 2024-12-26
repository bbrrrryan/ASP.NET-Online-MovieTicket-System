using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

[Authorize(Roles = "Admin")] // 限制整个控制器仅管理员可访问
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

        // Get snack names for search
        ViewBag.SnackName = searched.Select(s => s.SnackName).ToList();

        // Sort logic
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

        // Calculate statistics
        var totalPurchases = db.SnackItems.Sum(si => si.Quantity);
        var totalRevenue = db.SnackItems.Sum(si => si.totalprice);
        var newSnack = db.Snacks.OrderByDescending(sn => sn.SnackId).FirstOrDefault();

        // 获取所有Snack及其购买量
        var chartData = db.Snacks
            .GroupJoin(db.SnackItems, s => s.SnackId, si => si.SnackId, (s, siGroup) => new
            {
                SnackName = s.SnackName,
                TotalPurchase = siGroup.Sum(si => si.Quantity) // 即使没有关联的购买记录，默认会是0
            })
            .OrderByDescending(d => d.TotalPurchase) // 可选：按购买量排序
            .ToList();

        // 将数据传递到View
        ViewBag.SnackNames = chartData.Select(d => d.SnackName).ToList();
        ViewBag.PurchasesData = chartData.Select(d => d.TotalPurchase).ToList();

        var topSellingSnacks = db.Snacks
    .GroupJoin(db.SnackItems, s => s.SnackId, si => si.SnackId, (s, siGroup) => new
    {
        SnackId = s.SnackId,
        SnackName = s.SnackName,
        SnackPrice = s.SnackPrice,
        SnackPhotoURL = s.SnackPhotoURL,
        TotalPurchase = siGroup.Sum(si => si.Quantity)
    })
    .OrderByDescending(d => d.TotalPurchase) // Sort by total purchase quantity
    .Take(5) // Get the top 5 selling snacks
    .ToList();

        ViewBag.TopSellingSnacks = topSellingSnacks.Cast<dynamic>().ToList();



        var viewModel = new SnackInsertVM
        {
            Snacks = s,
            TotalPurchases = totalPurchases,
            TotalRevenue = totalRevenue,
            NewSnackName = newSnack?.SnackName ?? "No Snacks Available"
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
                    SnackPrice = vm.SnackPrice ?? 0m, // Provide a default value for null
                    IsAvailable = vm.IsAvailable ?? false, // Provide a default value for null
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

        public IActionResult SnackUpdate(string id)
        {
            var snack = db.Snacks.FirstOrDefault(s => s.SnackId == id);

            if (snack == null)
            {
                TempData["Error"] = "Snack not found.";
                return RedirectToAction("SnackManagement");
            }

            var model = new SnackUpdateVM
            {
                SnackId = snack.SnackId,
                SnackName = snack.SnackName,
                SnackPrice = snack.SnackPrice,
                IsAvailable = snack.IsAvailable,
                ExistingSnackPath = snack.SnackPhotoURL,
            };

            return View("SnackUpdate", model);
        }

        [HttpPost]
        public IActionResult UpdateSnack(SnackUpdateVM vm)
        {
            var snack = db.Snacks.Find(vm.SnackId);

            if (snack == null)
            {
                TempData["Error"] = "Snack not found.";
                return RedirectToAction("SnackManagement");
            }

            // Handle photo update logic
            if (vm.SnackURL != null)
            {
                // Delete old photo
                hp.DeletePhoto(snack.SnackPhotoURL, "snack");

                // Save new photo and update the URL
                snack.SnackPhotoURL = hp.SavePhoto(vm.SnackURL, "snack");
            }

            // Validate and update snack details
            if (ModelState.IsValid)
            {
                snack.SnackName = vm.SnackName;
                snack.SnackPrice = vm.SnackPrice;
                snack.IsAvailable = vm.IsAvailable;

                try
                {
                    db.SaveChanges();
                    TempData["Info"] = "Snack updated successfully.";
                    return RedirectToAction("SnackManagement");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);  // 输出错误信息到控制台
                    TempData["Error"] = "Error updating snack: " + ex.Message;
                }
            }

            // Retain the existing image path if validation fails
            vm.ExistingSnackPath = snack.SnackPhotoURL;
            return View("SnackUpdate", vm);
        }

        [HttpPost]
        public IActionResult SnackDelete(int? id)
        {
            var snack = db.Snacks.Find(id);

            if (snack != null)
            {
                // Delete associated photos
                hp.DeletePhoto(snack.SnackPhotoURL, "snack");

                // Remove the snack from the database
                db.Snacks.Remove(snack);
                db.SaveChanges();

                TempData["Info"] = "Snack deleted.";
            }

            return RedirectToAction("SnackManagement");
        }
    }
