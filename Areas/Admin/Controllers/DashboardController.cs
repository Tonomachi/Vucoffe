using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;

namespace VUCoffee.Areas.Admin.Controllers;

[Area("Admin"),Authorize(Roles="Admin")]
public class DashboardController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index(){ViewBag.Products=await db.Products.CountAsync();ViewBag.Orders=await db.Orders.CountAsync();ViewBag.Customers=await db.Users.CountAsync();ViewBag.Revenue=await db.Orders.Where(o=>o.Status=="Hoàn thành").SumAsync(o=>(decimal?)o.Total)??0;return View(await db.Orders.OrderByDescending(o=>o.CreatedAt).Take(8).ToListAsync());}
}
