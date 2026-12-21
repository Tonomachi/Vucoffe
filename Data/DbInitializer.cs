using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
    }
}
