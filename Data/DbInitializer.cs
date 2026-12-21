using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Models;

namespace VUCoffee.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var schemaCreated = await db.Database.EnsureCreatedAsync();
        if (db.Database.IsSqlServer())
        {
            await db.Database.ExecuteSqlRawAsync("""
                IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NOT NULL
                   AND OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
                   AND OBJECT_ID(N'dbo.CartPresetItems', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.CartPresetItems
                    (
                        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CartPresetItems PRIMARY KEY,
                        UserId nvarchar(450) NOT NULL,
                        ProductId int NOT NULL,
                        Quantity int NOT NULL,
                        CONSTRAINT UQ_CartPresetItems_User_Product UNIQUE (UserId, ProductId),
                        CONSTRAINT CK_CartPresetItems_Quantity CHECK (Quantity > 0),
                        CONSTRAINT FK_CartPresetItems_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id) ON DELETE CASCADE,
                        CONSTRAINT FK_CartPresetItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
                    );
                END;
                """);
        }
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        var configuration = services.GetRequiredService<IConfiguration>();
        var adminEmail = configuration["BootstrapAdmin:Email"];
        var adminPassword = configuration["BootstrapAdmin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Quản trị viên"
                };
                var createResult = await users.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                    throw new InvalidOperationException("Could not create the bootstrap admin account: " + string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }
            else if (!await users.CheckPasswordAsync(admin, adminPassword))
            {
                var resetToken = await users.GeneratePasswordResetTokenAsync(admin);
                var resetResult = await users.ResetPasswordAsync(admin, resetToken, adminPassword);
                if (!resetResult.Succeeded)
                    throw new InvalidOperationException("Could not reset the bootstrap admin password: " + string.Join("; ", resetResult.Errors.Select(e => e.Description)));
                admin.LockoutEnd = null;
                admin.AccessFailedCount = 0;
                await users.UpdateAsync(admin);
            }
            if (!await users.IsInRoleAsync(admin, "Admin"))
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

        if (!schemaCreated && demoProducts.Count == 0) return;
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
