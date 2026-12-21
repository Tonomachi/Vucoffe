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
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(ProductFormViewModel m){if(!ModelState.IsValid){await Categories();return View("Form",m);}var p=Build(m);p.Slug=await UniqueSlug(m.Name);db.Products.Add(p);await db.SaveChangesAsync();TempData["Notice"]="Đã tạo sản phẩm.";return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Edit(int id){var p=await db.Products.FindAsync(id);if(p is null)return NotFound();await Categories();return View("Form",new ProductFormViewModel{Id=p.Id,Name=p.Name,Description=p.Description,Price=p.Price,ImageUrl=p.ImageUrl,Stock=p.Stock,CategoryId=p.CategoryId,IsFeatured=p.IsFeatured,IsActive=p.IsActive});}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(ProductFormViewModel m){var p=await db.Products.FindAsync(m.Id);if(p is null)return NotFound();if(!ModelState.IsValid){await Categories();return View("Form",m);}p.Name=m.Name;p.Description=m.Description;p.Price=m.Price;p.ImageUrl=m.ImageUrl;p.Stock=m.Stock;p.CategoryId=m.CategoryId;p.IsFeatured=m.IsFeatured;p.IsActive=m.IsActive;p.Slug=await UniqueSlug(m.Name,p.Id);await db.SaveChangesAsync();TempData["Notice"]="Đã cập nhật sản phẩm.";return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var p=await db.Products.FindAsync(id);if(p is not null){p.IsActive=false;await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
    private async Task Categories()=>ViewBag.CategoryId=new SelectList(await db.Categories.OrderBy(c=>c.Name).ToListAsync(),"Id","Name");
    private static Product Build(ProductFormViewModel m)=>new(){Name=m.Name,Description=m.Description,Price=m.Price,ImageUrl=m.ImageUrl,Stock=m.Stock,CategoryId=m.CategoryId,IsFeatured=m.IsFeatured,IsActive=m.IsActive};
    private async Task<string> UniqueSlug(string name,int? id=null){var stem=string.Concat(name.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD).Where(c=>System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.NonSpacingMark)).Normalize(System.Text.NormalizationForm.FormC);stem=System.Text.RegularExpressions.Regex.Replace(stem,"[^a-z0-9]+","-").Trim('-');var slug=stem;var n=2;while(await db.Products.AnyAsync(p=>p.Slug==slug&&p.Id!=id))slug=$"{stem}-{n++}";return slug;}
}
