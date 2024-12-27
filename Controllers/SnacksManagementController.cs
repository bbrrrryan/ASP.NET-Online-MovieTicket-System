using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

[Authorize(Roles = "Admin")]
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

        ViewBag.SnackName = searched.Select(s => s.SnackName).ToList();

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

        ViewBag.TotalSnackCount = db.Snacks.Count(); // 计算整个 Movie 表的记录数

        var totalPurchases = db.SnackItems.Sum(si => si.Quantity);
        var totalRevenue = db.SnackItems.Sum(si => si.totalprice);
        var newSnack = db.Snacks.OrderByDescending(sn => sn.SnackId).FirstOrDefault();

        var chartData = db.Snacks
            .GroupJoin(db.SnackItems, s => s.SnackId, si => si.SnackId, (s, siGroup) => new
            {
                SnackName = s.SnackName,
                TotalPurchase = siGroup.Sum(si => si.Quantity)
            })
            .OrderByDescending(d => d.TotalPurchase)
            .ToList();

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
            .OrderByDescending(d => d.TotalPurchase)
            .Take(5)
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

        if (TempData["Info"] == null) // 仅在没有成功消息时显示欢迎信息
        {
            TempData["Info"] = "Welcome To Snacks Management.";
        }

        

        return View("SnackManagement", viewModel);
    }

    public string NextId()
    {
        var snackIds = db.Snacks.Select(s => s.SnackId).ToList();

        if (!snackIds.Any())
        {
            return "SN001";
        }

        var filteredIds = snackIds
            .Where(id => id.Length > 2 && id.StartsWith("SN"))
            .Select(id => int.TryParse(id.Substring(2), out var num) ? num : 0);

        int maxId = filteredIds.Any() ? filteredIds.Max() : 0;

        return $"SN{(maxId + 1).ToString("D3")}";
    }

    [HttpPost]
    public IActionResult SnackManagement(SnackInsertVM vm)
    {
        if (vm.SnackPhotoURL != null)
        {
            var errorMessage = hp.ValidatePhoto(vm.SnackPhotoURL);
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ModelState.AddModelError("snack", errorMessage);
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                var newSnack = new Snack
                {
                    SnackId = NextId(),
                    SnackName = vm.SnackName,
                    SnackPrice = vm.SnackPrice ?? 0m,
                    SnackDescription = vm.SnackDescription,
                    IsAvailable = vm.IsAvailable,
                    SnackPhotoURL = hp.SavePhoto(vm.SnackPhotoURL, "snack"),
                };

                db.Snacks.Add(newSnack);
                db.SaveChanges();

                TempData["Info"] = "Snack inserted successfully.";
                return RedirectToAction("SnackManagement");
            }
            catch (Exception ex)
            {
                TempData["Info"] = $"Error inserting snack: {ex.Message}";
            }
        }
        else
        {
            TempData["Info"] = "Snack insertion failed due to invalid data.";
        }

        var pageNumber = vm.Page ?? 1;
        var pageSize = 10;

        var pagedSnacks = db.Snacks.OrderBy(s => s.SnackName).ToPagedList(pageNumber, pageSize);

        vm.Snacks = pagedSnacks;

        return View("SnackManagement", vm);
    }

    public IActionResult SnackUpdate(string id)
    {
        var snack = db.Snacks.FirstOrDefault(s => s.SnackId == id);

        if (snack == null)
        {
            TempData["Info"] = "Snack not found.";
            return RedirectToAction("SnackManagement");
        }

        var model = new SnackUpdateVM
        {
            SnackId = snack.SnackId,
            SnackName = snack.SnackName,
            SnackPrice = snack.SnackPrice,
            SnackDescription = snack.SnackDescription,
            IsAvailable = snack.IsAvailable,
            ExistingSnackPath = snack.SnackPhotoURL,
        };

        TempData["Info"] = "Edit the details of the selected snack below.";
        return View("SnackUpdate", model);
    }

    [HttpPost]
    public IActionResult UpdateSnack(SnackUpdateVM vm)
    {
        var snack = db.Snacks.Find(vm.SnackId);

        if (snack == null)
        {
            TempData["Info"] = "Snack not found.";
            return RedirectToAction("SnackManagement");
        }

        if (vm.SnackURL != null)
        {
            hp.DeletePhoto(snack.SnackPhotoURL, "snack");
            snack.SnackPhotoURL = hp.SavePhoto(vm.SnackURL, "snack");
        }

        if (ModelState.IsValid)
        {
            try
            {
                snack.SnackName = vm.SnackName;
                snack.SnackPrice = vm.SnackPrice;
                snack.SnackDescription = vm.SnackDescription;
                snack.IsAvailable = vm.IsAvailable;

                db.SaveChanges();

                TempData["Info"] = "Snack updated successfully.";
                return RedirectToAction("SnackManagement");
            }
            catch (Exception ex)
            {
                TempData["Info"] = $"Error updating snack: {ex.Message}";
            }
        }
        else
        {
            TempData["Info"] = "Snack update failed due to invalid data.";
        }

        vm.ExistingSnackPath = snack.SnackPhotoURL;
        return View("SnackUpdate", vm);
    }

    [HttpPost]
    public IActionResult SnackDelete(string? id)
    {
        var snack = db.Snacks.Find(id);

        if (snack == null)
        {
            TempData["Info"] = $"Snack not found. Provided ID: {id}";
        }


        if (snack != null)
        {
            try
            {
                hp.DeletePhoto(snack.SnackPhotoURL, "snack");
                db.Snacks.Remove(snack);
                db.SaveChanges();

                TempData["Info"] = "Snack deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Info"] = $"Error deleting snack: {ex.Message}";
            }
        }
        else
        {
            TempData["Info"] = "Snack not found.";
        }

        return RedirectToAction("SnackManagement");
    }

    [HttpPost]
    public IActionResult SnackBulkDelete(string[] selectedIds)
    {
        if (selectedIds == null || !selectedIds.Any())
        {
            TempData["Info"] = "No snacks selected for deletion.";
            return RedirectToAction("SnackManagement");
        }

        foreach (var id in selectedIds)
        {
            var snack = db.Snacks.Find(id);
            if (snack != null)
            {
                try
                {
                    // 删除图片文件
                    hp.DeletePhoto(snack.SnackPhotoURL, "snack");
                    // 删除数据库中的记录
                    db.Snacks.Remove(snack);
                }
                catch (Exception ex)
                {
                    TempData["Info"] = $"Error deleting snack with ID {id}: {ex.Message}";
                    continue; // 继续删除其他项目
                }
            }
            else
            {
                TempData["Info"] = $"Snack with ID {id} not found.";
            }
        }

        try
        {
            db.SaveChanges();
            TempData["Info"] = "Selected snacks deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Info"] = $"Error saving changes: {ex.Message}";
        }

        return RedirectToAction("SnackManagement");
    }


}
