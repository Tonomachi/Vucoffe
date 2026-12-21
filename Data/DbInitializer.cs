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
        if (await db.Categories.AnyAsync()) return;
        var categories = new[]
        {
            new Category { Name="Cà phê hạt", Description="Hạt cà phê tuyển chọn, rang mới." },
            new Category { Name="Cà phê bột", Description="Cà phê xay phù hợp nhiều cách pha." },
            new Category { Name="Dụng cụ pha", Description="Dụng cụ dành cho góc cà phê tại nhà." }
        };
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();
        var products = new[]
        {
            ProductSeed("Arabica Cầu Đất", "arabica-cau-dat", "Hạt Arabica vùng cao, hương hoa và vị chua thanh cân bằng.", 185000, "https://images.unsplash.com/photo-1559525839-b184a4d698c7?auto=format&fit=crop&w=900&q=85", 35, true, categories[0]),
            ProductSeed("Robusta Honey", "robusta-honey", "Robusta sơ chế honey, hậu vị ngọt và đậm đà.", 145000, "https://images.unsplash.com/photo-1447933601403-0c6688de566e?auto=format&fit=crop&w=900&q=85", 42, true, categories[0]),
            ProductSeed("Blend VU Signature", "blend-vu-signature", "Phối trộn độc quyền cho tách cà phê cân bằng mỗi ngày.", 165000, "https://images.unsplash.com/photo-1442512595331-e89e73853f31?auto=format&fit=crop&w=900&q=85", 28, true, categories[0]),
            ProductSeed("Cà phê phin truyền thống", "ca-phe-phin-truyen-thong", "Cà phê rang xay đậm vị, dành cho cách pha phin Việt Nam.", 99000, "https://images.unsplash.com/photo-1511537190424-bbbab87ac5eb?auto=format&fit=crop&w=900&q=85", 50, false, categories[1]),
            ProductSeed("Cold Brew ủ lạnh", "cold-brew-u-lanh", "Hương vị nhẹ nhàng, dễ uống, phù hợp thưởng thức lạnh.", 125000, "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&w=900&q=85", 24, false, categories[1]),
            ProductSeed("Bộ phin inox VU", "bo-phin-inox-vu", "Phin inox bền chắc với thiết kế tối giản.", 89000, "https://images.unsplash.com/photo-1517701604599-bb29b565090c?auto=format&fit=crop&w=900&q=85", 18, false, categories[2])
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();
    }

    private static Product ProductSeed(string name, string slug, string description, decimal price, string image, int stock, bool featured, Category category) =>
        new() { Name=name, Slug=slug, Description=description, Price=price, ImageUrl=image, Stock=stock, IsFeatured=featured, Category=category, IsActive=true };
}
