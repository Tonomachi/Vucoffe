using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VUCoffee.Models;

namespace VUCoffee.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<CartPresetItem> CartPresetItems => Set<CartPresetItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Product>().HasIndex(x => x.Slug).IsUnique();
        builder.Entity<Product>().Property(x => x.Price).HasPrecision(18, 0);
        builder.Entity<Product>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_Price_NonNegative", "[Price] >= 0");
            t.HasCheckConstraint("CK_Products_Stock_NonNegative", "[Stock] >= 0");
        });
        builder.Entity<Order>().Property(x => x.Total).HasPrecision(18, 0);
        builder.Entity<Order>().ToTable(t => t.HasCheckConstraint("CK_Orders_Total_NonNegative", "[Total] >= 0"));
        builder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(18, 0);
        builder.Entity<OrderItem>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_OrderItems_UnitPrice_NonNegative", "[UnitPrice] >= 0");
            t.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "[Quantity] > 0");
        });
        builder.Entity<CartPresetItem>().HasIndex(x => new { x.UserId, x.ProductId }).IsUnique();
        builder.Entity<CartPresetItem>().Property(x => x.UserId).HasMaxLength(450);
        builder.Entity<CartPresetItem>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CartPresetItem>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Order>().HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
