using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Models;

namespace VUCoffee.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        if (!await db.Roles.AnyAsync())
        {
            var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in new[] { "Admin", "Customer" }) await roles.CreateAsync(new IdentityRole(role));
        }
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await users.FindByEmailAsync("admin@vucoffee.vn");
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = "admin@vucoffee.vn", Email = "admin@vucoffee.vn", EmailConfirmed = true, FullName = "Quản trị viên" };
            await users.CreateAsync(admin, "VuCoffee@123");
            await users.AddToRoleAsync(admin, "Admin");
        }

        // Remove only products seeded by the original demo initializer.
        var demoSlugs = new[]
        {
            "arabica-cau-dat", "robusta-honey", "blend-vu-signature",
            "ca-phe-phin-truyen-thong", "cold-brew-u-lanh", "bo-phin-inox-vu"
        };
        var demoProducts = await db.Products.Where(p => demoSlugs.Contains(p.Slug)).ToListAsync();
        var demoCategoryIds = demoProducts.Select(p => p.CategoryId).Distinct().ToArray();
        db.Products.RemoveRange(demoProducts);
        await db.SaveChangesAsync();

        // Delete the now-empty categories that belonged to those demo products.
        var emptyDemoCategories = await db.Categories
            .Where(c => demoCategoryIds.Contains(c.Id) && !db.Products.Any(p => p.CategoryId == c.Id))
            .ToListAsync();
        db.Categories.RemoveRange(emptyDemoCategories);
        await db.SaveChangesAsync();

        if (await db.Categories.AnyAsync()) return;

        var beans = new Category { Name = "Cà phê hạt", Description = "Cà phê hạt rang, quy cách tham khảo 250g." };
        var ground = new Category { Name = "Cà phê bột", Description = "Cà phê rang xay, quy cách tham khảo 250g." };
        db.Categories.AddRange(beans, ground);
        await db.SaveChangesAsync();

        db.Products.AddRange(
            MarketProduct("Arabica Đà Lạt rang mộc 250g", "arabica-da-lat-rang-moc-250g", "Cà phê Arabica rang mộc, gói 250g.", 250000, beans),
            MarketProduct("Robusta Đà Lạt rang mộc 250g", "robusta-da-lat-rang-moc-250g", "Cà phê Robusta rang mộc, gói 250g.", 220000, beans),
            MarketProduct("Robusta Cư M’gar 250g", "robusta-cu-mgar-250g", "Cà phê Robusta nguồn gốc Cư M’gar, gói 250g.", 110000, beans),
            MarketProduct("Catimor Núi Min 250g", "catimor-nui-min-250g", "Cà phê Catimor, gói 250g.", 190000, beans),
            MarketProduct("Arabica rang xay 250g", "arabica-rang-xay-250g", "Cà phê Arabica dạng rang xay, gói 250g.", 221000, ground),
            MarketProduct("Cà phê rang xay 250g", "ca-phe-rang-xay-250g", "Cà phê rang xay, gói 250g.", 180000, ground));
        await db.SaveChangesAsync();
    }

    private static Product MarketProduct(string name, string slug, string description, decimal price, Category category) =>
        new() { Name = name, Slug = slug, Description = description, Price = price, ImageUrl = "", Stock = 20, IsFeatured = false, Category = category, IsActive = true };
}
