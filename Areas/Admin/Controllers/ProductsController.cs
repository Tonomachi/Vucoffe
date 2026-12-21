using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using VUCoffee.Data;
using VUCoffee.Models;

namespace VUCoffee.Areas.Admin.Controllers;

[Area("Admin"),Authorize(Roles="Admin")]
public class ProductsController(ApplicationDbContext db, IWebHostEnvironment environment):Controller
{
    public async Task<IActionResult> Index()=>View(await db.Products.Include(p=>p.Category).OrderBy(p=>p.Name).ToListAsync());
    public async Task<IActionResult> Create(){await Categories();return View("Form",new ProductFormViewModel());}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel m)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == m.CategoryId))
            ModelState.AddModelError(nameof(m.CategoryId), "Danh mục không tồn tại.");
        await IsValidImageAsync(m.ImageFile);
        if (!ModelState.IsValid) { await Categories(); return View("Form", m); }
        var product = Build(m);
        product.Slug = await UniqueSlug(product.Name);
        if (m.ImageFile is { Length: > 0 }) product.ImageUrl = await StoreImageAsync(m.ImageFile);
        db.Products.Add(product);
        await db.SaveChangesAsync();
        TempData["Notice"] = "Đã tạo sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id){var p=await db.Products.FindAsync(id);if(p is null)return NotFound();await Categories();return View("Form",new ProductFormViewModel{Id=p.Id,Name=p.Name,Description=p.Description,Price=p.Price,CurrentImageUrl=p.ImageUrl,Stock=p.Stock,CategoryId=p.CategoryId,IsFeatured=p.IsFeatured,IsActive=p.IsActive});}
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel m)
    {
        var product = await db.Products.FindAsync(m.Id);
        if (product is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.Id == m.CategoryId))
            ModelState.AddModelError(nameof(m.CategoryId), "Danh mục không tồn tại.");
        await IsValidImageAsync(m.ImageFile);
        m.CurrentImageUrl = product.ImageUrl;
        if (!ModelState.IsValid) { await Categories(); return View("Form", m); }
        var oldImageUrl = product.ImageUrl;
        product.Name = m.Name.Trim();
        product.Description = m.Description.Trim();
        product.Price = m.Price;
        if (m.ImageFile is { Length: > 0 }) product.ImageUrl = await StoreImageAsync(m.ImageFile);
        product.Stock = m.Stock;
        product.CategoryId = m.CategoryId;
        product.IsFeatured = m.IsFeatured;
        product.IsActive = m.IsActive;
        product.Slug = await UniqueSlug(product.Name, product.Id);
        await db.SaveChangesAsync();
        if (!string.Equals(oldImageUrl, product.ImageUrl, StringComparison.Ordinal)) DeleteLocalImage(oldImageUrl);
        TempData["Notice"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var p=await db.Products.FindAsync(id);if(p is not null){p.IsActive=false;await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
    private async Task Categories()=>ViewBag.CategoryId=new SelectList(await db.Categories.OrderBy(c=>c.Name).ToListAsync(),"Id","Name");
    private static Product Build(ProductFormViewModel m)=>new(){Name=m.Name.Trim(),Description=m.Description.Trim(),Price=m.Price,ImageUrl="",Stock=m.Stock,CategoryId=m.CategoryId,IsFeatured=m.IsFeatured,IsActive=m.IsActive};
    private async Task<bool> IsValidImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0) return true;
        if (file.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.ImageFile), "Ảnh không được lớn hơn 5 MB.");
            return false;
        }
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.ImageFile), "Chỉ nhận ảnh JPG, PNG hoặc WebP.");
            return false;
        }
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header);
        var valid = extension switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 && header.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".webp" => read >= 12 && header.Take(4).SequenceEqual("RIFF"u8.ToArray()) && header.Skip(8).Take(4).SequenceEqual("WEBP"u8.ToArray()),
            _ => false
        };
        if (!valid) ModelState.AddModelError(nameof(ProductFormViewModel.ImageFile), "Tệp không đúng định dạng ảnh đã chọn.");
        return valid;
    }
    private async Task<string> StoreImageAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var uploadFolder = Path.Combine(environment.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadFolder);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using var output = new FileStream(Path.Combine(uploadFolder, fileName), FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(output);
        return $"/uploads/products/{fileName}";
    }
    private void DeleteLocalImage(string? imageUrl)
    {
        const string prefix = "/uploads/products/";
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith(prefix, StringComparison.Ordinal)) return;
        var fileName = Path.GetFileName(imageUrl);
        var path = Path.Combine(environment.WebRootPath, "uploads", "products", fileName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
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
