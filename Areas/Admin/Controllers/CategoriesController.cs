using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;
using VUCoffee.Models;

namespace VUCoffee.Areas.Admin.Controllers;

[Area("Admin"),Authorize(Roles="Admin")]
public class CategoriesController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()=>View(await db.Categories.Include(c=>c.Products).OrderBy(c=>c.Name).ToListAsync());
    public IActionResult Create()=>View(new Category());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(Category c){if(!ModelState.IsValid)return View(c);db.Categories.Add(c);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var c=await db.Categories.FindAsync(id);return c is null?NotFound():View(c);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Category c){if(!ModelState.IsValid)return View(c);db.Categories.Update(c);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var c=await db.Categories.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id==id);if(c is not null&&c.Products.Count==0){db.Categories.Remove(c);await db.SaveChangesAsync();}else TempData["Error"]="Chỉ xóa được danh mục chưa có sản phẩm.";return RedirectToAction(nameof(Index));}
}
