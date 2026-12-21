using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;

namespace VUCoffee.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.Include(p=>p.Category).Where(p=>p.IsActive).OrderByDescending(p=>p.IsFeatured).ThenBy(p=>p.Name).ToListAsync());
    public async Task<IActionResult> Shop(string? q, int? category, string sort="new")
    {
        var query=db.Products.Include(p=>p.Category).Where(p=>p.IsActive).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query=query.Where(p=>p.Name.Contains(q)||p.Description.Contains(q));
        if (category.HasValue) query=query.Where(p=>p.CategoryId==category);
        query=sort switch { "price-low"=>query.OrderBy(p=>p.Price), "price-high"=>query.OrderByDescending(p=>p.Price), _=>query.OrderByDescending(p=>p.CreatedAt) };
        ViewBag.Categories=await db.Categories.OrderBy(c=>c.Name).ToListAsync(); ViewBag.Query=q; ViewBag.Category=category; ViewBag.Sort=sort;
        return View(await query.ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var product=await db.Products.Include(p=>p.Category).FirstOrDefaultAsync(p=>p.Id==id&&p.IsActive);
        return product is null ? NotFound() : View(product);
    }
    public IActionResult About()=>View();
    public IActionResult Contact()=>View();
    public IActionResult Error()=>View();
}
