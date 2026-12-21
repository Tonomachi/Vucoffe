using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Data;
using VUCoffee.Models;

namespace VUCoffee.Areas.Admin.Controllers;

[Area("Admin"),Authorize(Roles="Admin")]
public class ProductsController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index()=>View(await db.Products.Include(p=>p.Category).OrderBy(p=>p.Name).ToListAsync());
    public async Task<IActionResult> Create(){await Categories();return View("Form",new ProductFormViewModel());}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel m)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == m.CategoryId))
            ModelState.AddModelError(nameof(m.CategoryId), "Danh mục không tồn tại.");
        if (!ModelState.IsValid) { await Categories(); return View("Form", m); }
        var product = Build(m);
        product.Slug = await UniqueSlug(product.Name);
        db.Products.Add(product);
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã tạo sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id){var p=await db.Products.FindAsync(id);if(p is null)return NotFound();await Categories();return View("Form",new ProductFormViewModel{Id=p.Id,Name=p.Name,Description=p.Description,Price=p.Price,ImageUrl=p.ImageUrl,Stock=p.Stock,CategoryId=p.CategoryId,IsFeatured=p.IsFeatured,IsActive=p.IsActive});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel m)
    {
        var product = await db.Products.FindAsync(m.Id);
        if (product is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.Id == m.CategoryId))
            ModelState.AddModelError(nameof(m.CategoryId), "Danh mục không tồn tại.");
        if (!ModelState.IsValid) { await Categories(); return View("Form", m); }
        product.Name = m.Name.Trim();
        product.Description = m.Description.Trim();
        product.Price = m.Price;
        product.ImageUrl = m.ImageUrl?.Trim() ?? "";
        product.Stock = m.Stock;
        product.CategoryId = m.CategoryId;
        product.IsFeatured = m.IsFeatured;
        product.IsActive = m.IsActive;
        product.Slug = await UniqueSlug(product.Name, product.Id);
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var p=await db.Products.FindAsync(id);if(p is not null){p.IsActive=false;await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
    private async Task Categories()=>ViewBag.CategoryId=new SelectList(await db.Categories.OrderBy(c=>c.Name).ToListAsync(),"Id","Name");
    private static Product Build(ProductFormViewModel m)=>new(){Name=m.Name.Trim(),Description=m.Description.Trim(),Price=m.Price,ImageUrl=m.ImageUrl?.Trim()??"",Stock=m.Stock,CategoryId=m.CategoryId,IsFeatured=m.IsFeatured,IsActive=m.IsActive};
    private async Task<string> UniqueSlug(string name, int? id = null)
    {
        var decomposed = name.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        var stem = string.Concat(decomposed.Where(c =>
            System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark));
        stem = System.Text.RegularExpressions.Regex.Replace(stem, "[^a-z0-9]+", "-").Trim('-');
        if (string.IsNullOrWhiteSpace(stem)) stem = "product";
        var slug = stem;
        var suffix = 2;
        while (await db.Products.AnyAsync(p => p.Slug == slug && p.Id != id))
            slug = $"{stem}-{suffix++}";
        return slug;
    }
}
