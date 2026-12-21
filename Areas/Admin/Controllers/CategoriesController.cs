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
    public IActionResult Create()=>View(new CategoryFormViewModel());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? "";
        if (await db.Categories.AnyAsync(c => c.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "Tên danh mục đã tồn tại.");
        if (!ModelState.IsValid) return View(model);
        db.Categories.Add(new Category { Name = model.Name, Description = model.Description?.Trim() });
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã tạo danh mục.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var c = await db.Categories.FindAsync(id);
        return c is null ? NotFound() : View(new CategoryFormViewModel { Id = c.Id, Name = c.Name, Description = c.Description });
    }
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? "";
        var category = await db.Categories.FindAsync(model.Id);
        if (category is null) return NotFound();
        if (await db.Categories.AnyAsync(c => c.Id != model.Id && c.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "Tên danh mục đã tồn tại.");
        if (!ModelState.IsValid) return View(model);
        category.Name = model.Name;
        category.Description = model.Description?.Trim();
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var c=await db.Categories.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id==id);if(c is not null&&c.Products.Count==0){db.Categories.Remove(c);await db.SaveChangesAsync();}else TempData["Error"]="Chỉ xóa được danh mục chưa có sản phẩm.";return RedirectToAction(nameof(Index));}
}
