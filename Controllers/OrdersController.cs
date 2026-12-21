using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;

namespace VUCoffee.Controllers;

[Authorize]
public class OrdersController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()=>View(await db.Orders.Include(o=>o.Items).Where(o=>o.User!.UserName==User.Identity!.Name).OrderByDescending(o=>o.CreatedAt).ToListAsync());
    public async Task<IActionResult> Details(int id){var order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id&&o.User!.UserName==User.Identity!.Name);return order is null?NotFound():View(order);}
}
