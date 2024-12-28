using Demo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Demo.Controllers;

[Authorize(Roles = "Admin")]
public class MembersManagementController : Controller
{
    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;

    public MembersManagementController(DB db, IWebHostEnvironment en, Helper hp)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
    }

    public IActionResult MemberManagement(string? name, string? sort, string? dir, int page = 1)
    {
        ViewBag.Name = name = name?.Trim() ?? "";

        // 查询角色为 "Member" 的数据并按名称筛选
        var searched = db.Persons.OfType<Member>()
                                 .Where(m => m.Role == "Member"
                                             && (string.IsNullOrEmpty(name) || m.Name.Contains(name)));

        ViewBag.MemberNames = searched.Select(m => m.Name).ToList();

        // 排序逻辑
        Func<Member, object> fn = sort switch
        {
            "Name" => m => m.Name,
            "RegistrationDate" => m => m.MemberRegistrationDate,
            _ => m => m.Name,
        };

        var sorted = dir == "des"
            ? searched.OrderByDescending(fn)
            : searched.OrderBy(fn);

        if (page < 1)
        {
            return RedirectToAction(null, new { name, sort, dir, page = 1 });
        }

        // 分页处理，每页显示10个结果
        var membersPaged = sorted.ToPagedList(page, 10);

        // 统计信息
        ViewBag.TotalMemberCount = db.Persons.OfType<Member>().Count(m => m.Role == "Member");

        // 本周注册数
        var startOfWeek = DateTime.Now.StartOfWeek(DayOfWeek.Monday); // 获取本周一
        ViewBag.TotalRegistrationsThisWeek = db.Persons.OfType<Member>()
            .Count(m => m.MemberRegistrationDate >= startOfWeek);

        // 本月注册数
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); // 获取本月1号
        ViewBag.TotalRegistrationsThisMonth = db.Persons.OfType<Member>()
            .Count(m => m.MemberRegistrationDate >= startOfMonth);

        // 最新注册会员
        var latestMember = db.Persons.OfType<Member>().OrderByDescending(m => m.MemberId).FirstOrDefault();
        ViewBag.LatestMemberName = latestMember?.Name ?? "No Members Available";

        // 计算每个会员的总消费
        var memberTotalSpend = db.SnackOrders
                                 .Where(so => so.Paid && so.PersonId != null) // 仅支付的订单
                                 .GroupBy(so => so.PersonId)
                                 .Select(g => new
                                 {
                                     PersonId = g.Key,
                                     TotalSpent = g.Sum(so => so.SnackItems.Sum(si => si.totalprice)) // 汇总每个订单的消费
                                 })
                                 .ToList();

        // 计算男女会员数量
        var totalMale = db.Persons.OfType<Member>().Count(m => m.Gender == "M");
        var totalFemale = db.Persons.OfType<Member>().Count(m => m.Gender == "F");

        var topSpendingMembers = db.SnackOrders
            .Where(so => so.Paid && so.PersonId != null)  // Only paid orders
            .GroupBy(so => so.PersonId)
            .Select(g => new
            {
                PersonId = g.Key,
                UserName = db.Persons
                            .Where(p => p.PersonId == g.Key)
                            .Select(p => p.Name)  // Get the Name from the Person table
                            .FirstOrDefault(),
                MemberPhotoURL = db.Members  // Use the Members table here
                            .Where(m => m.PersonId == g.Key)  // Get the corresponding Member
                            .Select(m => m.MemberPhotoURL)  // Get the MemberPhotoURL
                            .FirstOrDefault(),
                TotalSpent = g.Sum(so => so.SnackItems.Sum(si => si.totalprice))
            })
            .OrderByDescending(x => x.TotalSpent)
            .Take(5)
            .ToList();

        ViewBag.TopSpendingMembers = topSpendingMembers;



        // 将数据传递到视图模型
        var viewModel = new MemberInsertVM
        {
            Members = membersPaged,
            TotalRegistrations = db.Persons.OfType<Member>().Count(),
            LatestMemberName = ViewBag.LatestMemberName,
            TotalRegistrationsThisWeek = ViewBag.TotalRegistrationsThisWeek ?? 0,
            TotalRegistrationsThisMonth = ViewBag.TotalRegistrationsThisMonth ?? 0,
            TotalSpendPerMember = memberTotalSpend.ToDictionary(m => m.PersonId, m => m.TotalSpent),
            TotalMale = totalMale, // 传递男性会员数量
            TotalFemale = totalFemale // 传递女性会员数量
        };

        // 如果是 Ajax 请求返回部分视图
        if (Request.IsAjax())
        {
            return PartialView("_MembersTablePartial", viewModel);
        }

        // 默认视图返回
        if (TempData["Info"] == null) // 仅在没有成功消息时显示欢迎信息
        {
            TempData["Info"] = "Welcome To Member Management.";
        }

        return View("MemberManagement", viewModel);
    }









    public IActionResult MemberDeactivate(int id)
    {
        var member = db.Members.FirstOrDefault(m => m.MemberId == id);

        if (member == null)
        {
            TempData["Info"] = "Member not found.";
            return RedirectToAction("MemberManagement");
        }

        member.IsActive = false;
        db.SaveChanges();

        TempData["Info"] = $"Member '{member.Name}' has been deactivated.";
        return RedirectToAction("MemberManagement");
    }

    public IActionResult MemberActivate(int id)
    {
        var member = db.Members.FirstOrDefault(m => m.MemberId == id);

        if (member == null)
        {
            TempData["Info"] = "Member not found.";
            return RedirectToAction("MemberManagement");
        }

        member.IsActive = true;
        db.SaveChanges();

        TempData["Info"] = $"Member '{member.Name}' has been activated.";
        return RedirectToAction("MemberManagement");
    }

    [HttpPost]
    public IActionResult MemberBulkDeactivate(int[] selectedIds)
    {
        if (selectedIds == null || !selectedIds.Any())
        {
            TempData["Info"] = "No members selected for deactivation.";
            return RedirectToAction("MemberManagement");
        }

        foreach (var id in selectedIds)
        {
            var member = db.Members.Find(id);
            if (member != null)
            {
                try
                {
                    // 设置成员为非活跃状态
                    member.IsActive = false;
                }
                catch (Exception ex)
                {
                    TempData["Info"] = $"Error deactivating member with ID {id}: {ex.Message}";
                    continue; // 继续处理其他成员
                }
            }
            else
            {
                TempData["Info"] = $"Member with ID {id} not found.";
            }
        }

        try
        {
            db.SaveChanges();
            TempData["Info"] = "Selected members deactivated successfully.";
        }
        catch (Exception ex)
        {
            TempData["Info"] = $"Error saving changes: {ex.Message}";
        }

        return RedirectToAction("MemberManagement");
    }

}
